using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MergeBlast
{
    public sealed class StartPresentation : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _level;
        [SerializeField] private TextMeshProUGUI _wallet;
        [SerializeField] private Image _coin;
        [SerializeField] private RectTransform _hero;
        [SerializeField] private RectTransform _cannon;
        [SerializeField] private RectTransform[] _orbs;
        [SerializeField] private Image[] _particles;
        [SerializeField] private Image _launchGlow;

        private Vector2 _cannonOrigin;
        private Vector2[] _orbOrigins;
        private Color[] _particleColors;
        private Color _launchColor;
        private float _elapsed;

        private void Awake()
        {
            _cannonOrigin = _cannon.anchoredPosition;
            _orbOrigins = new Vector2[_orbs.Length];
            for (int i = 0; i < _orbs.Length; i++)
                _orbOrigins[i] = _orbs[i].anchoredPosition;
            _particleColors = new Color[_particles.Length];
            for (int i = 0; i < _particles.Length; i++)
                _particleColors[i] = _particles[i].color;
            _launchColor = _launchGlow.color;
        }

        internal void ShowProgress(int level, int wallet)
        {
            _level.SetText($"T{level}");
            _wallet.SetText(wallet.ToString(CultureInfo.InvariantCulture));
            var art = CraftPixArt.Money;
            if (art)
            {
                _coin.sprite = art;
                _coin.color = Color.white;
            }
        }

        private void OnEnable()
        {
            _elapsed = 0f;
            FitHero();
        }

        private void OnRectTransformDimensionsChange() => FitHero();

        private void FitHero()
        {
            if (!_hero)
                return;
            float availableWidth = ((RectTransform)transform).rect.width * .94f;
            _hero.localScale = Vector3.one * Mathf.Min(1f, availableWidth / _hero.rect.width);
        }

        private void OnDisable()
        {
            _elapsed = 0f;
            if (_orbOrigins == null)
                return;
            _cannon.anchoredPosition = _cannonOrigin;
            for (int i = 0; i < _orbs.Length; i++)
                _orbs[i].anchoredPosition = _orbOrigins[i];
            for (int i = 0; i < _particles.Length; i++)
                _particles[i].color = _particleColors[i];
            _launchGlow.color = _launchColor;
        }

        private void Update()
        {
            _elapsed += Time.unscaledDeltaTime;
            _cannon.anchoredPosition = _cannonOrigin + Vector2.up * (7f * Mathf.Sin(_elapsed * 1.65f));
            for (int i = 0; i < _orbs.Length; i++)
            {
                float phase = _elapsed * (.83f + i * .12f) + i * 1.6f;
                _orbs[i].anchoredPosition = _orbOrigins[i] + new Vector2(9f * Mathf.Sin(phase), 12f * Mathf.Sin(phase * 1.19f));
            }
            for (int i = 0; i < _particles.Length; i++)
            {
                var color = _particleColors[i];
                color.a *= .65f + .35f * Mathf.Sin(_elapsed * (1.3f + i * .08f) + i * 1.14f);
                _particles[i].color = color;
            }

            var glow = _launchColor;
            glow.a *= .82f + .18f * Mathf.Sin(_elapsed * 2.45f);
            _launchGlow.color = glow;
        }
    }
}
