using System.Collections.Generic;
using UnityEngine;

namespace MergeBlast
{
    public sealed class Projectile : MonoBehaviour
    {
        [SerializeField] private Transform _visual;
        [SerializeField] private SpriteRenderer _sprite;
        [SerializeField] private TrailRenderer _trail;

        private const float Skin = 0.002f;
        private const int MaxContactsPerStep = 8;
        private static readonly Color32[] Colors =
        {
            new(255, 152, 64, 255), new(67, 211, 255, 255), new(50, 230, 161, 255), new(170, 96, 255, 255)
        };

        private readonly List<RaycastHit2D> _hits = new(8);
        private ContactFilter2D _filter;
        private float _speed;
        private float _radius;
        private float _remaining;
        private int _damage;
        private int _remainingBounces;
        private int _boundaryLayer;
        private Vector2 _direction;
        private Collider2D _lastHit;
        private MergeFeedback _feedback;
        private Color _color;

        public void Initialize(CannonConfig config, int damage, LayerMask hitMask)
            => Initialize(damage, config.BulletSpeed, Vector2.up, 0, config.BulletLifetime, config.BulletRadius, hitMask, null);

        internal void Initialize(int damage, float speed, Vector2 direction, int remainingBounces,
            float lifetime, float radius, LayerMask hitMask, MergeFeedback feedback)
        {
            _speed = speed;
            _radius = radius;
            _remaining = lifetime;
            _damage = damage;
            _remainingBounces = Mathf.Clamp(remainingBounces, 0, Colors.Length - 1);
            _direction = direction.sqrMagnitude > 0f ? direction.normalized : Vector2.up;
            _boundaryLayer = LayerMask.NameToLayer("Boundary");
            _feedback = feedback;
            _color = Colors[_remainingBounces];
            _filter.SetLayerMask(hitMask);
            _filter.useTriggers = false;
            _visual.localScale = new Vector3(_radius, 2f * _radius, 1f);
            var art = CraftPixArt.Projectile(_remainingBounces);
            Color trailColor = _color;
            if (art)
            {
                _sprite.sprite = art;
                _visual.localScale = Vector3.one * (_radius * 3.2f / art.bounds.size.x);
                _sprite.color = Color.white;
                _trail.time = .065f;
                if (_remainingBounces == 2)
                    trailColor = new Color32(155, 255, 74, 255);
            }
            else
                _sprite.color = _color;
            _visual.up = _direction;
            _trail.startColor = trailColor;
            _trail.endColor = new Color(trailColor.r, trailColor.g, trailColor.b, 0f);
            _trail.startWidth = _radius * 0.85f;
            _trail.endWidth = 0f;
            _trail.Clear();
        }

        private void FixedUpdate()
        {
            float step = Mathf.Min(Time.fixedDeltaTime, _remaining);
            if (step <= 0f)
            {
                Despawn();
                return;
            }

            float distance = _speed * step;
            Vector2 origin = transform.position;
            for (int i = 0; i < MaxContactsPerStep && distance > 0f; i++)
            {
                if (!FindContact(origin, distance, out var hit, out var ball))
                {
                    origin += _direction * distance;
                    break;
                }

                var collider = hit.collider;
                Vector2 normal = hit.normal;
                Vector2 cornerNormal = CornerNormal(hit);
                Vector2 impact = hit.point;
                origin = hit.centroid;
                if (ball && ball.TryDamage(_damage, _direction, fromProjectile: true) && ball.IsActive)
                    _feedback?.PlayImpact(impact, _color);
                if (_remainingBounces == 0)
                {
                    transform.position = origin;
                    Despawn();
                    return;
                }

                _remainingBounces--;
                _lastHit = collider;
                _direction = Vector2.Reflect(_direction, normal).normalized;
                if (cornerNormal != Vector2.zero && Vector2.Dot(_direction, cornerNormal) < 0f)
                    _direction = Vector2.Reflect(_direction, cornerNormal).normalized;
                origin += (normal + cornerNormal) * Skin;
                distance -= hit.distance;
                _visual.up = _direction;
                _feedback?.PlayRicochet(impact, _color);
            }

            transform.position = origin;
            _remaining -= step;
            if (_remaining <= 0f)
                Despawn();
        }

        private bool FindContact(Vector2 origin, float distance, out RaycastHit2D contact, out Ball target)
        {
            _hits.Clear();
            Physics2D.CircleCast(origin, _radius, _direction, _filter, _hits, distance);
            // CircleCast returns the entire sweep in order. Ineligible colliders cannot hide a target behind them.
            foreach (var hit in _hits)
            {
                var collider = hit.collider;
                if (!collider || (collider == _lastHit && hit.distance <= Skin * 2f) ||
                    Vector2.Dot(_direction, hit.normal) >= -0.0001f)
                    continue;

                if (collider.gameObject.layer == _boundaryLayer)
                {
                    contact = hit;
                    target = null;
                    return true;
                }

                if (collider.TryGetComponent(out Ball ball) && ball.IsActive)
                {
                    // A cast starting in an overlap can return the reverse of the cast as its normal.
                    // Ignore that synthetic impact when the projectile is already leaving the circle.
                    if (hit.distance <= Skin * 2f && collider is CircleCollider2D circle &&
                        Vector2.Dot(_direction, origin - (Vector2)circle.transform.TransformPoint(circle.offset)) > 0f)
                        continue;

                    contact = hit;
                    target = ball;
                    return true;
                }
            }

            contact = default;
            target = null;
            return false;
        }

        private Vector2 CornerNormal(RaycastHit2D contact)
        {
            if (contact.collider.gameObject.layer != _boundaryLayer)
                return Vector2.zero;

            // Two walls touched at a corner count as one impact.
            foreach (var hit in _hits)
            {
                if (hit.distance > contact.distance + Skin)
                    break;
                if (hit.collider && hit.collider != contact.collider && hit.collider.gameObject.layer == _boundaryLayer &&
                    Mathf.Abs(hit.distance - contact.distance) <= Skin &&
                    Mathf.Abs(Vector2.Dot(contact.normal, hit.normal)) < 0.05f &&
                    Vector2.Dot(_direction, hit.normal) < -0.0001f)
                    return hit.normal;
            }

            return Vector2.zero;
        }

        private void Despawn()
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
        }
    }
}
