using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MergeBlast
{
    public sealed class BattleHud : MonoBehaviour
    {
        private const float WarningSeconds = 10f;
        private const float ShieldFeedbackDuration = .27f;
        private const float HintFadeSpeed = 8f;
        private static readonly Color TimerIdle = new Color32(238, 251, 255, 255);
        private static readonly Color TimerWarm = new Color32(255, 166, 82, 255);
        private static readonly Color TrackIdle = new Color32(44, 219, 251, 255);
        private static readonly Color TrackWarm = new Color32(255, 123, 46, 255);
        private static readonly Color ShieldOn = new Color32(65, 209, 250, 255);
        private static readonly Color ShieldOff = new Color32(49, 68, 96, 255);

        [SerializeField] private BattleController _battle;
        [SerializeField] private TextMeshProUGUI _coins;
        [SerializeField] private GameplayInput _input;
        [SerializeField] private TextMeshProUGUI _timer;
        [SerializeField] private Image _timeProgress;
        [SerializeField] private Image[] _heartIcons;
        [SerializeField] private Image[] _shieldSegments;
        [SerializeField] private TextMeshProUGUI _difficulty;
        [SerializeField] private GameObject _dragHint;
        [SerializeField] private GameObject _bombHint;
        [SerializeField] private Image _damageFlash;
        [SerializeField] private Color _damageColor = new Color32(255, 64, 93, 255);
        [SerializeField, Range(0f, 1f)] private float _flashOpacity = 0.20f;
        [SerializeField, Min(0.01f)] private float _flashDuration = 0.15f;
        [SerializeField, Min(0.01f)] private float _lifePulseDuration = 0.28f;

        private BattleSession _session;
        private CanvasGroup _dragGroup;
        private CanvasGroup _bombGroup;
        private float[] _heartFade;
        private int _shownHearts;
        private int _shownShield;
        private int _shownSeconds = -1;
        private int _shieldStart;
        private int _shieldEnd;
        private float _shieldPulse;
        private float _flashRemaining;
        private bool _allowBombHint;
        private bool _dragHintVisible;
        private bool _bombHintVisible;

        private void Awake()
        {
            _heartFade = new float[_heartIcons.Length];
            _dragGroup = _dragHint.GetComponent<CanvasGroup>();
            _bombGroup = _bombHint.GetComponent<CanvasGroup>();
        }

        private void OnEnable()
        {
            _battle.Changed += Refresh;
            _input.Dragged += HideDragHint;
            Refresh();
        }

        private void OnDisable()
        {
            _battle.Changed -= Refresh;
            _input.Dragged -= HideDragHint;
            ShowFirstBattleHints(false);
            ResetFeedback();
            _session = null;
        }

        private void Update()
        {
            if (_battle.IsSuspended)
                return;

            UpdateTimer();
            RefreshBombHint();
            UpdateHint(_dragGroup, _dragHintVisible);
            UpdateHint(_bombGroup, _bombHintVisible);

            float step = Time.unscaledDeltaTime;
            if (_flashRemaining > 0f)
            {
                _flashRemaining = Mathf.Max(0f, _flashRemaining - step);
                DrawFlash();
            }

            for (int i = 0; i < _heartFade.Length; i++)
            {
                if (_heartFade[i] <= 0f)
                    continue;
                _heartFade[i] = Mathf.Max(0f, _heartFade[i] - step);
                DrawHeart(i);
            }

            if (_shieldPulse > 0f)
            {
                _shieldPulse = Mathf.Max(0f, _shieldPulse - step);
                DrawShield();
            }
        }

        internal void ShowFirstBattleHints(bool visible)
        {
            _allowBombHint = visible;
            _dragHintVisible = visible;
            _bombHintVisible = false;
            _dragGroup.alpha = 0f;
            _bombGroup.alpha = 0f;
            _dragHint.SetActive(visible);
            _bombHint.SetActive(false);
        }

        private void HideDragHint(float _) => _dragHintVisible = false;

        private void RefreshBombHint() =>
            _bombHintVisible = _allowBombHint && _session?.BombsDetonated == 0 && _battle.HasActiveBomb;

        private static void UpdateHint(CanvasGroup group, bool visible)
        {
            if (visible && !group.gameObject.activeSelf)
                group.gameObject.SetActive(true);
            group.alpha = Mathf.MoveTowards(group.alpha, visible ? 1f : 0f, Time.unscaledDeltaTime * HintFadeSpeed);
            if (!visible && group.alpha == 0f && group.gameObject.activeSelf)
                group.gameObject.SetActive(false);
        }

        private void UpdateTimer()
        {
            if (_session == null)
                return;

            float remaining = (float)_session.Remaining;
            int seconds = (int)Math.Ceiling(_session.Remaining);
            if (seconds != _shownSeconds)
            {
                _shownSeconds = seconds;
                _timer.SetText(GameFlowController.FormatTime(seconds));
            }

            _timeProgress.fillAmount = remaining / (float)_session.Duration;
            float urgency = Mathf.Sqrt(Mathf.Clamp01(1f - remaining / WarningSeconds));
            float pulse = urgency * (.5f + .5f * Mathf.Cos(remaining * 12f));
            _timer.color = Color.Lerp(Color.Lerp(TimerIdle, TimerWarm, urgency), TimerWarm, .24f * pulse);
            _timeProgress.color = Color.Lerp(TrackIdle, TrackWarm, urgency + (1f - urgency) * pulse * .32f);
            _timer.rectTransform.localScale = Vector3.one * (1f + .035f * pulse);
        }

        private void Refresh()
        {
            var session = _battle.Session;
            if (session == null)
                return;

            if (session != _session)
            {
                _session = session;
                _shownSeconds = -1;
                _shownHearts = session.Hearts;
                _shownShield = session.ShieldCharges;
                _difficulty.SetText("WAVE LEVEL  {0:0}", session.DifficultyLevel);
                ResetFeedback();
            }
            else
            {
                if (session.Hearts < _shownHearts)
                {
                    for (int i = session.Hearts; i < _shownHearts; i++)
                        _heartFade[i] = _lifePulseDuration;
                    _flashRemaining = _flashDuration;
                    DrawFlash();
                }
                if (session.ShieldCharges != _shownShield)
                {
                    _shieldStart = Mathf.Min(_shownShield, session.ShieldCharges);
                    _shieldEnd = Mathf.Max(_shownShield, session.ShieldCharges);
                    _shieldPulse = ShieldFeedbackDuration;
                }
                _shownHearts = session.Hearts;
                _shownShield = session.ShieldCharges;
            }

            for (int i = 0; i < _heartIcons.Length; i++)
                DrawHeart(i);
            DrawShield();
            _coins.SetText("{0}", session.EarnedCoins);
            RefreshBombHint();
            UpdateTimer();
        }

        private void DrawHeart(int index)
        {
            var icon = _heartIcons[index];
            float fade = Mathf.Clamp01(_heartFade[index] / _lifePulseDuration);
            bool full = index < _shownHearts;
            icon.enabled = full || fade > 0f;
            icon.color = new Color(1f, 1f, 1f, full ? 1f : fade * fade);
            icon.rectTransform.localScale = Vector3.one * (full ? 1f : Mathf.Lerp(.67f, 1.12f, fade));
        }

        private void DrawShield()
        {
            for (int i = 0; i < _shieldSegments.Length; i++)
            {
                bool full = i < _shownShield;
                float pulse = i >= _shieldStart && i < _shieldEnd ? _shieldPulse / ShieldFeedbackDuration : 0f;
                _shieldSegments[i].color = Color.Lerp(full ? ShieldOn : ShieldOff, full ? TimerIdle : ShieldOn, pulse * .64f);
                _shieldSegments[i].rectTransform.localScale = Vector3.one * (1f + pulse * .10f);
            }
        }

        private void DrawFlash()
        {
            Color color = _damageColor;
            color.a *= _flashOpacity * (_flashRemaining / _flashDuration);
            _damageFlash.color = color;
            _damageFlash.enabled = _flashRemaining > 0f;
        }

        private void ResetFeedback()
        {
            _flashRemaining = _shieldPulse = 0f;
            Array.Clear(_heartFade, 0, _heartFade.Length);
            for (int i = 0; i < _heartIcons.Length; i++)
            {
                _heartIcons[i].color = Color.white;
                _heartIcons[i].rectTransform.localScale = Vector3.one;
                _heartIcons[i].enabled = i < _shownHearts;
            }
            DrawFlash();
            DrawShield();
            _timer.color = TimerIdle;
            _timer.rectTransform.localScale = Vector3.one;
            _timeProgress.color = TrackIdle;
        }
    }
}
