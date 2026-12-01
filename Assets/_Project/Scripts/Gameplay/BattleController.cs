using System;
using System.Collections.Generic;
using UnityEngine;

namespace MergeBlast
{
    public sealed class BattleController : MonoBehaviour
    {
        [SerializeField] private BattleConfig _config;
        [SerializeField] private GameplayInput _input;
        [SerializeField] private CannonController _cannon;
        [SerializeField] private CannonShooter _shooter;
        [SerializeField] private BallSpawner _spawner;
        [SerializeField] private MergeSystem _merge;
        [SerializeField] private MergeFeedback _mergeFeedback;
        [SerializeField] private ShieldConfig _shieldConfig;
        [SerializeField] private ShieldView _shieldView;

        private double _startedAt;
        private float _baseFixedDeltaTime;
        private float _scaleBeforeSuspend;
        private bool _skipResumeFrame;
        private readonly List<Ball> _bombTargets = new();

        public BattleSession Session { get; private set; }
        internal bool HasActiveBomb => _spawner.ActiveBomb != null;
        public bool IsSuspended => Session?.IsSuspended == true;
        public bool IsInvulnerable => Session?.IsInvulnerableAt(Time.time) == true;
        public event Action Changed;
        public event Action<BattleResult> Finished;

        private void Awake() => _baseFixedDeltaTime = Time.fixedDeltaTime;

        private void OnEnable() => _spawner.BallDestroyed += OnBallDestroyed;

        private void Start()
        {
            if (Session == null)
                StopRuntime();
        }

        private void Update()
        {
            if (Session?.IsActive != true || IsSuspended)
                return;

            if (_skipResumeFrame)
            {
                _startedAt += Time.deltaTime;
                _skipResumeFrame = false;
                return;
            }

            Session.SetElapsed(Time.timeAsDouble - _startedAt);
            _merge.ResolvePending(Session);
            if (Session.Remaining > 0d)
                _spawner.Tick(Session.Elapsed, Time.deltaTime);
        }

        private void LateUpdate()
        {
            if (IsSuspended || Session == null || Session.Result != null)
                return;

            // FixedUpdate contacts and Update bomb outcomes take precedence over a win on this frame.
            if (Session.Hearts == 0)
                Session.SetElapsed(Time.timeAsDouble - _startedAt);
            var result = Session.TryFinish();
            if (result != null)
            {
                StopRuntime();
                Finished?.Invoke(result);
            }
            else if (!Session.IsActive && _spawner.Session != null)
                StopRuntime();
        }

        internal void StartBattle(CannonLevelData level, float shotsPerSecond, int ricochetLevel,
            int difficultyLevel, DifficultyConfig.Tier difficulty)
        {
            StopRuntime();
            GameAudio.ClearBattle();
            Session = new BattleSession(_config, difficultyLevel);
            _spawner.BeginBattle(Session, difficulty);
            _startedAt = Time.timeAsDouble;
            _cannon.BeginBattle();
            _input.SetAcceptInput(true);
            _shooter.BeginBattle(level, shotsPerSecond, ricochetLevel);
            Changed?.Invoke();
        }

        public void HandleCannonContact(Ball ball, Vector2 cannonPosition)
        {
            var session = Session;
            if (IsSuspended || session?.IsActive != true || !ball || ball.Session != session || !ball.IsActive ||
                !session.TryTakeContact(Time.time, out bool absorbed))
                return;

            if (absorbed)
                _shieldView.PlayHit(ball.ClosestPoint(cannonPosition), session.ShieldCharges);
            else
                GameAudio.Play(GameAudio.Cue.Damage);
            if (session.IsActive)
                ball.BounceFromCannon(cannonPosition);

            Changed?.Invoke();
        }

        private void OnBallDestroyed(Ball ball, int reward, Vector2 position)
        {
            var session = ball.Session;
            if (session != Session || session?.AddReward(reward) != true)
                return;

            session.RecordDestroyedBall();
            if (ball.Type == Ball.Kind.Shield)
            {
                GameAudio.Play(GameAudio.Cue.Shield);
                session.RestoreShield(_shieldConfig.ShieldCharges);
                _shieldView.PlayAcquire(position, ball.Radius, session.ShieldCharges, _shieldConfig.ShieldCharges);
            }
            Changed?.Invoke();
        }

        internal void AddReward(BattleSession session, int reward)
        {
            if (session == Session && session?.AddReward(reward) == true)
                Changed?.Invoke();
        }

        internal void ResolveBomb(BombBall bomb, BombBall.Outcome outcome)
        {
            BattleSession session = bomb.Session;
            if (IsSuspended || session != Session || !session.IsActive)
                return;

            Vector2 center = bomb.Position;
            if (outcome == BombBall.Outcome.TimedOut)
            {
                if (session.TryLoseHeart(Time.time, ignoreInvulnerability: true))
                {
                    GameAudio.Play(GameAudio.Cue.Miss);
                    session.RecordBombMiss();
                    if (session.IsActive)
                        _mergeFeedback.PlayBomb(center, bomb.Radius, timedOut: true);
                    Changed?.Invoke();
                }
                return;
            }

            GameAudio.Play(GameAudio.Cue.Bomb);
            session.RecordBombDetonation();
            _spawner.CopyActiveTo(_bombTargets);
            AddReward(session, bomb.Nominal);
            foreach (var ball in _bombTargets)
            {
                if (session.IsActive && ball && ball.Session == session)
                    ball.TryDamage(bomb.Nominal, Vector2.zero);
            }
            _bombTargets.Clear();
            if (session.IsActive)
                _mergeFeedback.PlayBomb(center, bomb.Radius, timedOut: false);
        }

        internal void SetSuspended(bool suspended)
        {
            if (Session?.IsActive != true || IsSuspended == suspended)
                return;

            Session.IsSuspended = suspended;
            _input.SetAcceptInput(!suspended);
            _mergeFeedback.SetSuspended(suspended);
            _shieldView.SetSuspended(suspended);
            if (suspended)
            {
                _cannon.HoldPosition();
                _scaleBeforeSuspend = Time.timeScale;
                Time.timeScale = 0f;
            }
            else
            {
                Time.timeScale = _scaleBeforeSuspend;
                _skipResumeFrame = true;
            }
        }

        private void OnDisable()
        {
            if (_spawner != null)
                _spawner.BallDestroyed -= OnBallDestroyed;
            StopRuntime();
        }

        private void StopRuntime()
        {
            _skipResumeFrame = false;
            Session?.End();
            if (_merge != null)
                _merge.Clear();
            if (_mergeFeedback != null)
                _mergeFeedback.Clear();
            if (_shieldView != null)
                _shieldView.Clear();
            if (_input != null)
                _input.SetAcceptInput(false);
            if (_cannon != null)
                _cannon.EndBattle();
            if (_shooter != null)
                _shooter.EndBattle();
            if (_spawner != null)
                _spawner.Clear();
            Time.timeScale = 1f;
            Time.fixedDeltaTime = _baseFixedDeltaTime;
        }
    }
}
