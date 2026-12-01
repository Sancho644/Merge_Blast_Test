using System;
using System.Collections.Generic;
using UnityEngine;

namespace MergeBlast
{
    public sealed class BattleController : MonoBehaviour
    {
        [SerializeField] private BattleConfig _config;
        [SerializeField] private ProgressionConfig _progression;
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
        private readonly List<Ball> _bombTargets = new();

        public BattleSession Session { get; private set; }
        public bool IsInvulnerable => Session?.IsInvulnerableAt(Time.time) == true;
        public event Action Changed;

        private void Awake() => _baseFixedDeltaTime = Time.fixedDeltaTime;

        private void OnEnable() => _spawner.BallDestroyed += OnBallDestroyed;

        private void Start() => StartBattle();

        private void Update()
        {
            if (Session?.IsActive != true)
            {
                if (_spawner.Session != null)
                    StopRuntime();
                return;
            }

            _merge.ResolvePending(Session);
            _spawner.Tick(Time.timeAsDouble - _startedAt, Time.deltaTime);
        }

        public void StartBattle()
        {
            StopRuntime();
            Session = new BattleSession(_config);
            _spawner.BeginBattle(Session);
            _startedAt = Time.timeAsDouble;
            _cannon.BeginBattle();
            _input.SetAcceptInput(true);
            _shooter.BeginBattle(_progression.CannonLevels[0]);
            Changed?.Invoke();
        }

        public void HandleCannonContact(Ball ball, Vector2 cannonPosition)
        {
            var session = Session;
            if (session?.IsActive != true || !ball || ball.Session != session || !ball.IsActive ||
                !session.TryTakeContact(Time.time, out bool absorbed))
                return;

            if (absorbed)
                _shieldView.PlayHit(ball.ClosestPoint(cannonPosition), session.ShieldCharges);
            if (session.IsActive)
                ball.BounceFromCannon(cannonPosition);

            Changed?.Invoke();
        }

        private void OnBallDestroyed(Ball ball, int reward, Vector2 position)
        {
            var session = ball.Session;
            if (session != Session || session?.AddReward(reward) != true)
                return;

            if (ball.Type == Ball.Kind.Shield)
            {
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
            if (session != Session || !session.IsActive)
                return;

            Vector2 center = bomb.Position;
            if (outcome == BombBall.Outcome.TimedOut)
            {
                if (session.TryLoseHeart(Time.time, ignoreInvulnerability: true))
                {
                    if (!session.IsActive)
                        StopRuntime();
                    _mergeFeedback.PlayBomb(center, bomb.Radius, timedOut: true);
                    Changed?.Invoke();
                }
                return;
            }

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

        private void OnDisable()
        {
            if (_spawner != null)
                _spawner.BallDestroyed -= OnBallDestroyed;
            StopRuntime();
        }

        private void StopRuntime()
        {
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
