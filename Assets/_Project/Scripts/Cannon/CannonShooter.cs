using UnityEngine;

namespace MergeBlast
{
    public sealed class CannonShooter : MonoBehaviour
    {
        [SerializeField] private Transform _shootPoint;
        [SerializeField] private Transform _projectiles;
        [SerializeField] private Projectile _prefab;
        [SerializeField] private CannonConfig _config;
        [SerializeField] private LayerMask _hitMask;
        [SerializeField] private MergeFeedback _feedback;

        private int _damage;
        private int _bounces;
        private float _shotInterval;
        private float _cooldown;
        private bool _firing;
        private CannonAppearance _appearance;

        internal Transform ShootPoint => _shootPoint;

        private void Awake() => _appearance = GetComponentInChildren<CannonAppearance>(true);

        public void BeginBattle(CannonLevelData level, float shotsPerSecond, int bounces)
        {
            _damage = level.Damage;
            _bounces = bounces;
            _firing = shotsPerSecond > 0f;
            _shotInterval = _firing ? 1f / shotsPerSecond : 0f;
            _cooldown = 0f;
        }

        public void EndBattle()
        {
            _firing = false;
            _appearance?.StopShot();
            if (_projectiles == null)
                return;

            foreach (Transform shot in _projectiles)
            {
                shot.gameObject.SetActive(false);
                Destroy(shot.gameObject);
            }
        }

        private void FixedUpdate()
        {
            if (!_firing)
                return;

            _cooldown -= Time.fixedDeltaTime;
            if (_cooldown > 0f)
                return;

            _cooldown += _shotInterval;
            var shot = Instantiate(_prefab, _shootPoint.position, Quaternion.identity, _projectiles);
            shot.Initialize(_damage, _config.BulletSpeed, _shootPoint.up, _bounces,
                _config.BulletLifetime, _config.BulletRadius, _hitMask, _feedback);
            _appearance?.PlayShot(_shotInterval);
            GameAudio.Play(GameAudio.Cue.Shot);
        }
    }
}
