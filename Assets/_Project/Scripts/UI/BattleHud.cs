using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MergeBlast
{
    public sealed class BattleHud : MonoBehaviour
    {
        [SerializeField] private BattleController _battle;
        [SerializeField] private TextMeshProUGUI _lives;
        [SerializeField] private TextMeshProUGUI _coins;
        [SerializeField] private TextMeshProUGUI _shieldCharges;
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
        [SerializeField, Min(1f)] private float _lifePulseScale = 1.22f;

        private BattleSession _session;
        private int _shownHearts;
        private int _shownSeconds = -1;
        private Color _idleLifeColor;
        private Vector3 _idleLifeScale;
        private float _damageElapsed;
        private bool _damageFeedbackActive;
        private bool _showBombHint;

        private void Awake()
        {
            _idleLifeColor = _lives.color;
            _idleLifeScale = _lives.rectTransform.localScale;
        }

        private void OnEnable()
        {
            _battle.Changed += Refresh;
            _input.Dragged += HideDragHint;
            Refresh();
        }

        private void OnDisable()
        {
            StopDamageFeedback();
            _session = null;
            ShowFirstBattleHints(false);

            if (_battle != null)
                _battle.Changed -= Refresh;
            if (_input != null)
                _input.Dragged -= HideDragHint;
        }

        private void Update()
        {
            if (_battle.IsSuspended)
                return;

            UpdateTimer();
            RefreshBombHint();
            if (!_damageFeedbackActive)
                return;
            _damageElapsed += Time.unscaledDeltaTime;
            if (_damageElapsed >= Mathf.Max(_flashDuration, _lifePulseDuration))
                StopDamageFeedback();
            else
                DrawDamageFeedback();
        }

        internal void ShowFirstBattleHints(bool visible)
        {
            _dragHint.SetActive(visible);
            _showBombHint = visible;
            _bombHint.SetActive(false);
        }

        private void HideDragHint(float _) => _dragHint.SetActive(false);

        private void RefreshBombHint()
        {
            bool visible = _showBombHint && _session?.BombsDetonated == 0 && _battle.HasActiveBomb;
            if (_bombHint.activeSelf != visible)
                _bombHint.SetActive(visible);
        }

        private void UpdateTimer()
        {
            var session = _battle.Session;
            if (session == null)
                return;

            int seconds = (int)Math.Ceiling(session.Remaining);
            if (seconds != _shownSeconds)
            {
                _shownSeconds = seconds;
                _timer.SetText(GameFlowController.FormatTime(seconds));
            }
            _timeProgress.fillAmount = (float)(session.Remaining / session.Duration);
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
                _difficulty.SetText("WAVE LEVEL  {0}", session.DifficultyLevel);
                StopDamageFeedback();
            }
            else if (session.Hearts < _shownHearts)
            {
                _damageElapsed = 0f;
                _damageFeedbackActive = true;
                DrawDamageFeedback();
            }

            _shownHearts = session.Hearts;
            for (int i = 0; i < _heartIcons.Length; i++)
                _heartIcons[i].color = i < session.Hearts ? _damageColor : new Color32(82, 96, 120, 255);
            for (int i = 0; i < _shieldSegments.Length; i++)
                _shieldSegments[i].color = i < session.ShieldCharges ? new Color32(0, 217, 255, 255) : new Color32(82, 96, 120, 255);
            _lives.SetText("{0}", session.Hearts);
            _coins.SetText("{0}", session.EarnedCoins);
            _shieldCharges.SetText("SHIELD  {0}", session.ShieldCharges);
            RefreshBombHint();
            UpdateTimer();
        }

        private void DrawDamageFeedback()
        {
            float flash = 1f - Mathf.Clamp01(_damageElapsed / _flashDuration);
            Color color = _damageColor;
            color.a *= _flashOpacity * flash;
            _damageFlash.color = color;
            _damageFlash.enabled = flash > 0f;

            float pulse = 1f - Mathf.Clamp01(_damageElapsed / _lifePulseDuration);
            _lives.color = Color.Lerp(_idleLifeColor, _damageColor, pulse);
            _lives.rectTransform.localScale = _idleLifeScale * Mathf.Lerp(1f, _lifePulseScale, pulse);
            if (_shownHearts < _heartIcons.Length)
                _heartIcons[_shownHearts].rectTransform.localScale = Vector3.one * Mathf.Lerp(1f, _lifePulseScale, pulse);
        }

        private void StopDamageFeedback()
        {
            foreach (var heart in _heartIcons)
                heart.rectTransform.localScale = Vector3.one;
            _damageFeedbackActive = false;
            _damageElapsed = 0f;
            if (_damageFlash != null)
            {
                Color color = _damageColor;
                color.a = 0f;
                _damageFlash.color = color;
                _damageFlash.enabled = false;
            }
            if (_lives != null)
            {
                _lives.color = _idleLifeColor;
                _lives.rectTransform.localScale = _idleLifeScale;
            }
        }
    }
}
