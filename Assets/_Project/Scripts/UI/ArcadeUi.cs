using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MergeBlast
{
    public sealed class ArcadeUi : MonoBehaviour
    {
        [SerializeField] private Image[] _currencyIcons;
        [SerializeField] private CannonPreview _startCannon;
        [SerializeField] private CannonPreview _metaCannon;
        [SerializeField] private Image[] _damageSegments;
        [SerializeField] private Image[] _rateSegments;
        [SerializeField] private Image[] _ricochetSegments;
        [SerializeField] private ArcadeScreenMotion _resultsMotion;
        [SerializeField] private TextMeshProUGUI _reward;
        [SerializeField] private TextMeshProUGUI _outcome;
        [SerializeField] private Image _resultMark;
        [SerializeField] private Sprite _victoryMark;
        [SerializeField] private Sprite _defeatMark;
        [SerializeField] private Image _ricochetIcon;
        [SerializeField] private Sprite _lockedIcon;
        [SerializeField] private Sprite _upgradeIcon;
        [SerializeField] private RectTransform[] _coins;
        [SerializeField] private TextMeshProUGUI _wallet;
        [SerializeField] private ArcadeScreenMotion _metaMotion;

        private static readonly Color Victory = new Color32(50, 230, 161, 255);
        private static readonly Color Danger = new Color32(255, 64, 93, 255);
        private static readonly Color Cyan = new Color32(0, 217, 255, 255);
        private static readonly Color Gold = new Color32(255, 218, 69, 255);
        private static readonly Color Violet = new Color32(170, 96, 255, 255);
        private static readonly Color Inactive = new Color32(82, 96, 120, 255);
        private static readonly Color White = new Color32(241, 247, 255, 255);
        private int _total;
        private int _rewardShown = -1;
        private float _rewardTime;
        private TextMeshProUGUI _changed;
        private float _purchaseTime;

        private void Awake()
        {
            var coin = CraftPixArt.Money;
            if (!coin)
                return;
            foreach (var icon in _currencyIcons)
                UseLocalCoin(icon, coin);
            foreach (var particle in _coins)
                UseLocalCoin(particle.GetComponent<Image>(), coin);
        }

        private static void UseLocalCoin(Image image, Sprite coin)
        {
            image.sprite = coin;
            image.color = Color.white;
            image.preserveAspect = true;
        }

        internal void ShowStart(CannonLevelData cannon) => _startCannon.Show(cannon);

        internal void ShowMeta(PlayerProgression progress)
        {
            _metaCannon.Show(progress.Cannon);
            _wallet.SetText("{0}", progress.Wallet);
            Fill(_damageSegments, progress.Cannon.Level, Victory);
            Fill(_rateSegments, progress.FireRateLevel, Cyan);
            Fill(_ricochetSegments, progress.RicochetLevel, Violet);
            _ricochetIcon.sprite = progress.RicochetState == PlayerProgression.PurchaseState.Locked ? _lockedIcon : _upgradeIcon;
        }

        private static void Fill(Image[] segments, int active, Color color)
        {
            for (int i = 0; i < segments.Length; i++)
                segments[i].color = i < active ? color : Inactive;
        }

        internal void ShowResult(BattleResult result)
        {
            bool victory = result.Outcome == BattleOutcome.Victory;
            _outcome.color = victory ? Victory : Danger;
            _resultMark.sprite = victory ? _victoryMark : _defeatMark;
            _resultMark.color = victory ? Gold : Danger;
            _total = result.TotalReward;
            _rewardTime = 0;
            _rewardShown = -1;
            DrawReward(0f);
        }

        internal void ConfirmPurchase(TextMeshProUGUI label)
        {
            ClearPurchase();
            _changed = label;
            _purchaseTime = 0f;
            DrawPurchase(0f);
        }

        private void Update()
        {
            float step = Time.unscaledDeltaTime;
            if (_resultsMotion.isActiveAndEnabled && _rewardTime < 0.62f)
            {
                _rewardTime += step;
                DrawReward(Mathf.Clamp01(_rewardTime / 0.62f));
            }

            if (!_changed)
                return;
            if (!_metaMotion.isActiveAndEnabled || (_purchaseTime += step) >= 0.35f)
                ClearPurchase();
            else
                DrawPurchase(_purchaseTime / 0.35f);
        }

        internal void LeaveResults()
        {
            _rewardTime = 0.62f;
            DrawReward(1f);
        }

        internal void ClearPurchase()
        {
            if (!_changed)
                return;
            _changed.color = White;
            _changed.rectTransform.localScale = Vector3.one;
            _wallet.color = Gold;
            _wallet.rectTransform.localScale = Vector3.one;
            _changed = null;
        }

        private void DrawReward(float progress)
        {
            float eased = 1f - (1f - progress) * (1f - progress) * (1f - progress);
            int value = Mathf.RoundToInt(eased * _total);
            if (value != _rewardShown)
            {
                _rewardShown = value;
                _reward.SetText("{0}", value);
            }
            for (int i = 0; i < _coins.Length; i++)
            {
                var coin = _coins[i];
                float angle = (25 + i * 32) * Mathf.Deg2Rad;
                coin.anchoredPosition = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (110f + 150f * eased);
                coin.localScale = Vector3.one * (1f - progress);
                coin.gameObject.SetActive(_total > 0 && progress < 1f);
            }
        }

        private void DrawPurchase(float progress)
        {
            float pulse = 1f - progress;
            float scale = 1f + Mathf.Sin(progress * Mathf.PI) * 0.075f;
            _changed.color = Color.Lerp(White, Victory, pulse);
            _changed.rectTransform.localScale = Vector3.one * scale;
            _wallet.color = Color.Lerp(Gold, Victory, pulse);
            _wallet.rectTransform.localScale = Vector3.one * scale;
        }
    }
}
