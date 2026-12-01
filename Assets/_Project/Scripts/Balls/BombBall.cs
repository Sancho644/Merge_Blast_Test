using System;
using TMPro;
using UnityEngine;

namespace MergeBlast
{
    public sealed class BombBall : MonoBehaviour
    {
        public enum Outcome { Inactive, Active, PlayerDetonated, TimedOut, Removed }

        private const int RingSegments = 48;
        private const float RingRadius = 1.12f;
        private static readonly Color Warning = new Color32(255, 64, 93, 255);

        [SerializeField] private Rigidbody2D _body;
        [SerializeField] private CircleCollider2D _collider;
        [SerializeField] private Transform _visual;
        [SerializeField] private SpriteRenderer _orb;
        [SerializeField] private Sprite[] _frames;
        [SerializeField] private TextMeshPro _number;
        [SerializeField] private LineRenderer _track;
        [SerializeField] private LineRenderer _timer;

        private BallConfig _physics;
        private Collider2D _floor;
        private float _duration;
        private double _deadline;
        private Action<BombBall, Outcome> _resolved;

        public Outcome State { get; private set; }
        public int Nominal { get; private set; }
        internal BattleSession Session { get; private set; }
        internal Vector2 Position => _body.position;
        internal float Radius { get; private set; }
        internal Vector2 TapCenter => _visual.position;
        internal float TapRadius { get; private set; }
        internal double Remaining => Math.Max(0d, _deadline - Time.timeAsDouble);

        internal void Initialize(BombConfig config, BallConfig physics, BallConfig.Tier tier, Collider2D floor,
            PhysicsMaterial2D bounce, Vector2 velocity, BattleSession session, Action<BombBall, Outcome> resolved)
        {
            _physics = physics;
            _floor = floor;
            _duration = config.Duration;
            _deadline = Time.timeAsDouble + _duration;
            _resolved = resolved;
            Nominal = tier.Nominal;
            Radius = tier.Radius;
            TapRadius = Radius * config.TapRadiusMultiplier;
            Session = session;
            State = Outcome.Active;
            _body.gravityScale = physics.GravityScale;
            _body.linearVelocity = velocity;
            _collider.radius = Radius;
            _collider.sharedMaterial = bounce;
            _visual.localScale = new Vector3(Radius, Radius, 1f);
            _number.SetText("{0}", Nominal);
            _track.widthMultiplier = Radius * 0.18f;
            _timer.widthMultiplier = Radius * 0.145f;
            _track.startColor = _track.endColor = new Color32(58, 22, 38, 255);
            SetArc(_track, 1f);
            SetArc(_timer, 1f);
            _timer.startColor = _timer.endColor = Warning;
        }

        internal bool IsWithinTapZone(Vector2 point) =>
            isActiveAndEnabled && State == Outcome.Active && Session?.IsActive == true &&
            (point - TapCenter).sqrMagnitude <= TapRadius * TapRadius;

        public bool TryDetonate()
        {
            if (!isActiveAndEnabled || State != Outcome.Active || Session?.IsActive != true || Session.IsSuspended)
                return false;

            // The deadline wins even when input Update runs before this component's Update.
            Outcome outcome = Time.timeAsDouble < _deadline ? Outcome.PlayerDetonated : Outcome.TimedOut;
            Resolve(outcome);
            return outcome == Outcome.PlayerDetonated;
        }

        private void Update()
        {
            if (State != Outcome.Active || Session?.IsActive != true || Session.IsSuspended)
                return;

            if (Time.timeAsDouble >= _deadline)
                Resolve(Outcome.TimedOut);
        }

        private void LateUpdate()
        {
            if (State != Outcome.Active)
                return;

            float remaining = (float)Remaining;
            float age = _duration - remaining;
            float pulse = remaining <= 2f ? 0.5f + 0.5f * Mathf.Sin(age * (remaining <= 1f ? 48f : 16f)) : 0f;
            _orb.transform.localScale = Vector3.one * (1f + 0.12f * pulse);
            if (_frames.Length > 0)
                _orb.sprite = _frames[Mathf.FloorToInt(Mathf.Max(0f, age) * 12f) % _frames.Length];
            _orb.color = Color.Lerp(Color.white, new Color32(255, 92, 114, 255), pulse * 0.65f);
            _visual.rotation = Quaternion.identity;
            SetArc(_timer, Mathf.Clamp01(remaining / _duration));
            _timer.startColor = _timer.endColor = Color.Lerp(Warning, Color.white, pulse * 0.7f);
        }

        private void OnCollisionEnter2D(Collision2D collision) => BounceFromFloor(collision);
        private void OnCollisionStay2D(Collision2D collision) => BounceFromFloor(collision);

        private void BounceFromFloor(Collision2D collision)
        {
            if (State == Outcome.Active && collision.collider == _floor && _body.linearVelocityY < _physics.MinFloorBounceSpeed)
                _body.linearVelocityY = _physics.MinFloorBounceSpeed;
        }

        internal void Cancel()
        {
            if (State == Outcome.Active)
                Resolve(Outcome.Removed);
        }

        private void Resolve(Outcome outcome)
        {
            State = outcome;
            _collider.enabled = false;
            gameObject.SetActive(false);
            Destroy(gameObject);
            Action<BombBall, Outcome> callback = _resolved;
            _resolved = null;
            if (outcome != Outcome.Removed)
                callback?.Invoke(this, outcome);
        }

        private static void SetArc(LineRenderer line, float fraction)
        {
            int segments = Mathf.CeilToInt(RingSegments * fraction);
            line.positionCount = segments + 1;
            for (int i = 0; i <= segments; i++)
            {
                float angle = Mathf.Min(i / (float)RingSegments, fraction) * 2f * Mathf.PI;
                line.SetPosition(i, RingRadius * new Vector3(Mathf.Sin(angle), Mathf.Cos(angle)));
            }
        }
    }
}
