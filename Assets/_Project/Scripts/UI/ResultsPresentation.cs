using System;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MergeBlast
{
    public sealed class ResultsPresentation : MonoBehaviour
    {
        private const float CountDelay = .12f;
        private const float CountDuration = .75f;
        private const float PunchDuration = .19f;
        private const float Duration = CountDelay + CountDuration + PunchDuration;
        private static readonly Color Victory = new Color32(98, 248, 183, 255);
        private static readonly Color Defeat = new Color32(255, 142, 119, 255);

        [SerializeField] private Image _wordmark;
        [SerializeField] private Sprite _victoryWordmark;
        [SerializeField] private Sprite _defeatWordmark;
        [SerializeField] private TMP_Text _subtitle;
        [SerializeField] private Image _aura;
        [SerializeField] private CanvasGroup _heading;
        [SerializeField] private CanvasGroup _rewardGroup;
        [SerializeField] private CanvasGroup _stats;
        [SerializeField] private CanvasGroup _actions;
        [SerializeField] private Image _coin;
        [SerializeField] private Image _rays;
        [SerializeField] private TMP_Text _reward;
        [SerializeField] private TMP_Text _survived;
        [SerializeField] private TMP_Text _battleCoins;
        [SerializeField] private TMP_Text _victoryBonus;
        [SerializeField] private Image[] _particles;

        private int _total;
        private int _shown = -1;
        private bool _victory;
        private float _elapsed;

        internal void Present(BattleResult result)
        {
            _victory = result.Outcome == BattleOutcome.Victory;
            var accent = _victory ? Victory : Defeat;
            _wordmark.sprite = _victory ? _victoryWordmark : _defeatWordmark;
            _wordmark.gameObject.name = "Outcome wordmark";
            _subtitle.SetText(_victory ? "WAVE COMPLETED" : "MISSION FAILED");
            _subtitle.color = accent;
            _aura.color = new Color(accent.r, accent.g, accent.b, _victory ? .30f : .19f);
            _rays.enabled = _victory;
            _survived.SetText(GameFlowController.FormatTime(result.SurvivalTime));
            _battleCoins.SetText(result.EarnedCoins.ToString(CultureInfo.InvariantCulture));
            _victoryBonus.SetText(result.VictoryBonus.ToString(CultureInfo.InvariantCulture));
            _total = result.TotalReward;

            foreach (var particle in _particles)
                particle.sprite = _coin.sprite;

            if (isActiveAndEnabled)
                Begin();
        }

        private void OnEnable() => Begin();

        private void Begin()
        {
            _elapsed = 0f;
            Draw();
        }

        private void Update()
        {
            if (_elapsed >= Duration)
                return;
            _elapsed = Mathf.Min(Duration, _elapsed + Time.unscaledDeltaTime);
            Draw();
        }

        private void Draw()
        {
            float title = Reveal(_elapsed, 0f, _victory ? .26f : .20f);
            _heading.alpha = Mathf.Lerp(.38f, 1f, title);
            float arrival = _victory ? .925f : .985f;
            float lift = _victory ? .022f * Mathf.Sin(Mathf.PI * title) : 0f;
            _heading.transform.localScale = Vector3.one * (Mathf.Lerp(arrival, 1f, title) + lift);
            _rewardGroup.alpha = Mathf.Lerp(.22f, 1f, Reveal(_elapsed, .075f, .29f));
            _stats.alpha = Mathf.Lerp(.16f, 1f, Reveal(_elapsed, .165f, .25f));
            _actions.alpha = Mathf.Lerp(.80f, 1f, Reveal(_elapsed, .24f, .20f));

            float progress = Mathf.Clamp01((_elapsed - CountDelay) / CountDuration);
            double missing = 1d - progress;
            SetReward(progress == 1f ? _total : (int)Math.Round(_total * (1d - missing * missing * missing)));
            float punch = Mathf.Clamp01((_elapsed - CountDelay - CountDuration) / PunchDuration);
            _reward.rectTransform.localScale = Vector3.one * (1f + (_total > 0 ? .072f * Mathf.Sin(punch * Mathf.PI) : 0f));
            _rays.color = new Color(1f, 1f, 1f, Mathf.Lerp(.72f, 1f, Mathf.Sin(Mathf.PI * progress)));
            DrawParticles(progress);
        }

        private void DrawParticles(float progress)
        {
            for (int i = 0; i < _particles.Length; i++)
            {
                var image = _particles[i];
                float phase = Mathf.Clamp01((progress - .027f * (i % 4)) / .89f);
                bool visible = _total > 0 && phase > 0f && phase < 1f && (_victory || i < 5);
                image.gameObject.SetActive(visible);
                if (!visible)
                    continue;

                float angle = (25f + 36f * i) * Mathf.Deg2Rad;
                float distance = Mathf.Lerp(105f, _victory ? 294f : 237f, phase);
                var rect = image.rectTransform;
                rect.anchoredPosition = new Vector2(Mathf.Cos(angle), .66f * Mathf.Sin(angle)) * distance;
                rect.localScale = Vector3.one * Mathf.Lerp(.85f, .42f, phase);
                rect.localRotation = Quaternion.Euler(0f, 0f, (i % 2 == 0 ? 45f : -45f) * phase);
                image.color = new Color(1f, 1f, 1f, Mathf.Sin(phase * Mathf.PI) * (_victory ? .92f : .55f));
            }
        }

        private static float Reveal(float time, float delay, float duration)
        {
            float remaining = 1f - Mathf.Clamp01((time - delay) / duration);
            return 1f - remaining * remaining;
        }

        private void SetReward(int value)
        {
            if (_shown == value)
                return;
            _shown = value;
            _reward.SetText(value.ToString(CultureInfo.InvariantCulture));
        }

        private void OnDisable()
        {
            _elapsed = Duration;
            SetReward(_total);
            _heading.alpha = _rewardGroup.alpha = _stats.alpha = _actions.alpha = 1f;
            _heading.transform.localScale = _reward.rectTransform.localScale = Vector3.one;
            _rays.color = Color.white;
            foreach (var image in _particles)
            {
                var rect = image.rectTransform;
                rect.anchoredPosition = Vector2.zero;
                rect.localRotation = Quaternion.identity;
                rect.localScale = Vector3.one;
                image.color = Color.white;
                image.gameObject.SetActive(false);
            }
        }
    }
}
