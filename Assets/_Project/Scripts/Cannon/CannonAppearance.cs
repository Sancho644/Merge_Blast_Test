using UnityEngine;

namespace MergeBlast
{
    public sealed class CannonAppearance : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _body;
        [SerializeField] private SpriteRenderer _barrel;
        [SerializeField] private SpriteRenderer _accent;
        [SerializeField] private SpriteRenderer _configuredVisual;

        private SpriteRenderer[] _marks;
        private Sprite[] _firingFrames;
        private Sprite[] _flashFrames;
        private SpriteRenderer _muzzleFlash;
        private float _shotStarted;
        private float _shotDuration;

        internal void Show(CannonLevelData level)
        {
            StopShot();
            _firingFrames = level.LocalFiringFrames;
            bool hasLocalArt = _firingFrames.Length > 0;
            bool custom = hasLocalArt || level.Visual != null;
            _configuredVisual.sprite = hasLocalArt ? _firingFrames[0] : level.Visual;
            // Each local sprite uses the calibrated idle muzzle as its pivot, including recoil frames.
            var shooter = GetComponentInParent<CannonShooter>();
            _configuredVisual.transform.localPosition = hasLocalArt && shooter
                ? transform.InverseTransformPoint(shooter.ShootPoint.position)
                : Vector3.zero;
            _configuredVisual.enabled = custom;
            _body.enabled = _barrel.enabled = _accent.enabled = !custom;
            if (!custom && _marks == null)
                CreateMarks();

            if (_marks == null)
                return;
            _body.color = BodyColorFor(level.Level);
            for (int i = 0; i < _marks.Length; i++)
                _marks[i].enabled = !custom && i < level.Level;
        }

        internal void PlayShot(float shotInterval)
        {
            if (_firingFrames == null || _firingFrames.Length == 0)
                return;

            _shotStarted = Time.time;
            _shotDuration = Mathf.Min(.24f, shotInterval * .94f);
            _configuredVisual.sprite = _firingFrames[0];
            _flashFrames ??= CraftPixArt.Flash;
            if (_flashFrames.Length == 0)
                return;

            if (!_muzzleFlash)
            {
                _muzzleFlash = new GameObject("Local muzzle flash").AddComponent<SpriteRenderer>();
                _muzzleFlash.transform.SetParent(transform, false);
                _muzzleFlash.sharedMaterial = _configuredVisual.sharedMaterial;
                _muzzleFlash.sortingLayerID = _configuredVisual.sortingLayerID;
                _muzzleFlash.sortingOrder = _configuredVisual.sortingOrder + 1;
                _muzzleFlash.transform.localScale = Vector3.one * .47f;
            }
            _muzzleFlash.transform.localPosition = _configuredVisual.transform.localPosition;
            _muzzleFlash.sprite = _flashFrames[0];
            _muzzleFlash.enabled = true;
        }

        private void LateUpdate()
        {
            if (_shotDuration <= 0f)
                return;
            float progress = (Time.time - _shotStarted) / _shotDuration;
            if (progress >= 1f)
            {
                StopShot();
                return;
            }

            _configuredVisual.sprite = _firingFrames[Mathf.Clamp((int)(progress * _firingFrames.Length), 0, _firingFrames.Length - 1)];
            if (_muzzleFlash)
                _muzzleFlash.sprite = _flashFrames[Mathf.Clamp((int)(progress * _flashFrames.Length), 0, _flashFrames.Length - 1)];
        }

        internal void StopShot()
        {
            _shotDuration = 0f;
            if (_firingFrames?.Length > 0)
                _configuredVisual.sprite = _firingFrames[0];
            if (_muzzleFlash)
                _muzzleFlash.enabled = false;
        }

        internal static Color BodyColorFor(int level) =>
            Color.Lerp(new Color32(30, 147, 184, 255), new Color32(136, 94, 247, 255),
                Mathf.Clamp01((level - 1) / 9f));

        private void CreateMarks()
        {
            _marks = new SpriteRenderer[10];
            for (int i = 0; i < _marks.Length; i++)
            {
                var mark = new GameObject("Level mark").AddComponent<SpriteRenderer>();
                mark.transform.SetParent(transform, false);
                mark.transform.localPosition = new Vector3((i - 4.5f) * 0.045f, 0.018f, 0f);
                mark.transform.localScale = new Vector3(0.028f, 0.07f, 1f);
                mark.sprite = _accent.sprite;
                mark.sharedMaterial = _accent.sharedMaterial;
                mark.sortingOrder = _accent.sortingOrder + 1;
                mark.color = new Color32(181, 250, 255, 255);
                _marks[i] = mark;
            }
        }
    }
}
