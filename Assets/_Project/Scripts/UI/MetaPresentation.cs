using System;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MergeBlast
{
    public sealed class MetaPresentation : MonoBehaviour
    {
        internal enum Track { Damage, FireRate, Ricochet }

        private const float PurchaseDuration = .42f;
        private static readonly Color Ink = new Color32(9, 29, 49, 255);
        private static readonly Color Light = new Color32(226, 244, 255, 255);
        private static readonly Color Gold = new Color32(255, 215, 119, 255);
        private static readonly Color Cyan = new Color32(77, 228, 250, 255);
        private static readonly Color Socket = new Color32(47, 64, 87, 255);

        [Serializable]
        private sealed class Offer
        {
            [SerializeField] private Color _accent;
            [SerializeField] private TMP_Text _level;
            [SerializeField] private TMP_Text _value;
            [SerializeField] private TMP_Text _detail;
            [SerializeField] private TMP_Text _action;
            [SerializeField] private TMP_Text _price;
            [SerializeField] private Image _priceIcon;
            [SerializeField] private Image _lock;
            [SerializeField] private Image _plate;
            [SerializeField] private Image _flash;
            [SerializeField] private Image[] _segments;
            [SerializeField] private Button _button;

            private int _filled;

            public int SegmentCount => _segments.Length;

            public void Show(string level, string value, string detail, int? price,
                PlayerProgression.PurchaseState state, int filled, Sprite money)
            {
                _filled = filled;
                _level.SetText(level);
                _value.SetText(value);
                _detail.SetText(detail);
                bool affordable = state == PlayerProgression.PurchaseState.Affordable;
                bool locked = state == PlayerProgression.PurchaseState.Locked;
                bool max = state == PlayerProgression.PurchaseState.Max;
                _button.interactable = affordable;
                Color inactivePlate = new Color32(46, 65, 87, 255);
                _plate.color = affordable ? _accent : max ? Color.Lerp(inactivePlate, _accent, .18f) : inactivePlate;
                _action.color = affordable ? Ink : max ? Color.Lerp(Light, _accent, .39f) : Light;
                var actionRect = _action.rectTransform;
                actionRect.anchorMin = new Vector2(locked ? .230f : .09f, max ? .25f : .483f);
                actionRect.anchorMax = new Vector2(.91f, max ? .75f : .921f);
                _action.SetText(state switch
                {
                    PlayerProgression.PurchaseState.Affordable => "UPGRADE",
                    PlayerProgression.PurchaseState.NotEnoughCoins => "NOT ENOUGH\nCOINS",
                    PlayerProgression.PurchaseState.Locked => "LOCKED",
                    _ => "MAX LEVEL"
                });
                _lock.enabled = locked;
                _price.SetText(price?.ToString(CultureInfo.InvariantCulture) ?? string.Empty);
                _price.color = affordable ? Ink : Gold;
                _priceIcon.enabled = price.HasValue;
                if (money)
                    _priceIcon.sprite = money;
                Fill(_segments, filled, _accent);
            }

            public void DrawPurchase(float glow, float punch)
            {
                _flash.enabled = glow > 0f;
                _flash.color = Alpha(_accent, .33f * glow);
                _value.color = Color.Lerp(Light, _accent, glow * .46f);
                _value.rectTransform.localScale = Vector3.one * (1f + .068f * punch);
                if (_filled > 0 && _filled <= _segments.Length)
                    _segments[_filled - 1].color = Color.Lerp(_accent, Light, glow * .72f);
            }
        }

        [SerializeField] private CannonPreview _cannon;
        [SerializeField] private TMP_Text _cannonLevel;
        [SerializeField] private Image[] _cannonSegments;
        [SerializeField] private Image _scan;
        [SerializeField] private TMP_Text _wallet;
        [SerializeField] private TMP_Text _wave;
        [SerializeField] private Offer _damage;
        [SerializeField] private Offer _fireRate;
        [SerializeField] private Offer _ricochet;

        private RectTransform _modelRoot;
        private Vector2 _modelOrigin;
        private CannonLevelData _model;
        private Offer _activeOffer;
        private bool _resizeModel;
        private bool _scanCannon;
        private float _idleTime;
        private float _purchaseTime;

        private void Awake()
        {
            _modelRoot = (RectTransform)_cannon.transform;
            _modelOrigin = _modelRoot.anchoredPosition;
        }

        internal void Show(PlayerProgression progress, int nextWaveLevel)
        {
            var cannon = progress.Cannon;
            _model = cannon;
            _cannon.Show(cannon);
            _cannonLevel.SetText($"T{cannon.Level}");
            _wallet.SetText(progress.Wallet.ToString(CultureInfo.InvariantCulture));
            _wave.SetText(nextWaveLevel.ToString(CultureInfo.InvariantCulture));
            Fill(_cannonSegments, cannon.Level, Cyan);

            var money = CraftPixArt.Money;
            var nextCannon = progress.NextCannon;
            string damage = nextCannon is { } next && next.Damage != cannon.Damage
                ? $"{cannon.Damage} <size=65%>›</size> {next.Damage}" : cannon.Damage.ToString(CultureInfo.InvariantCulture);
            string tier = nextCannon is { } nextTier
                ? $"T{cannon.Level} › T{nextTier.Level}" + (nextTier.Damage == cannon.Damage ? "  ·  SAME DAMAGE" : string.Empty)
                : "TOP CANNON TIER";
            _damage.Show($"T{cannon.Level}", damage + " <size=56%>DMG</size>", tier, nextCannon?.UpgradeCost,
                progress.CannonState, cannon.Level, money);

            var currentRate = progress.FireRate.ShotsPerSecond;
            var nextRate = progress.NextFireRate;
            string rate = nextRate is { } newRate ? $"{Rate(currentRate)} <size=65%>›</size> {Rate(newRate.ShotsPerSecond)}" : Rate(currentRate);
            _fireRate.Show($"LV {progress.FireRateLevel:00}", rate + " <size=56%>SHOTS/S</size>",
                nextRate.HasValue ? $"LV {progress.FireRateLevel:00} › LV {progress.FireRateLevel + 1:00}" : "TOP FIRE RATE",
                nextRate?.UpgradeCost, progress.FireRateState, progress.FireRateLevel, money);

            int ricochet = progress.RicochetLevel;
            var nextBounce = progress.NextRicochet;
            string bounces = nextBounce is { } bounce ? $"{ricochet} <size=65%>›</size> {bounce.Level}" : ricochet.ToString(CultureInfo.InvariantCulture);
            _ricochet.Show($"{ricochet} / {_ricochet.SegmentCount}", bounces + " <size=56%>REFLECTIONS</size>",
                nextBounce is { } requirement ? $"REQUIRES T{requirement.RequiredCannonLevel}" : "MAX REFLECTIONS",
                nextBounce?.Price, progress.RicochetState, ricochet, money);
        }

        internal void ConfirmPurchase(Track track)
        {
            ClearPurchase();
            _activeOffer = track switch { Track.Damage => _damage, Track.FireRate => _fireRate, _ => _ricochet };
            _scanCannon = track == Track.Damage;
            _purchaseTime = 0f;
            DrawPurchase(0f);
        }

        private void OnEnable() => _resizeModel = true;

        private void OnRectTransformDimensionsChange() => _resizeModel = true;

        private void Update()
        {
            if (_resizeModel && _model.Level > 0)
            {
                _cannon.Show(_model);
                _resizeModel = false;
            }

            float step = Time.unscaledDeltaTime;
            _idleTime += step;
            _modelRoot.anchoredPosition = _modelOrigin + Vector2.up * (5f * Mathf.Sin(_idleTime * 1.65f));

            if (_activeOffer == null)
                return;
            _purchaseTime += step;
            if (_purchaseTime >= PurchaseDuration)
                ClearPurchase();
            else
                DrawPurchase(_purchaseTime / PurchaseDuration);
        }

        private void DrawPurchase(float progress)
        {
            float glow = (1f - progress) * (1f - progress);
            float punch = Mathf.Sin(progress * Mathf.PI);
            _activeOffer.DrawPurchase(glow, punch);
            _wallet.color = Color.Lerp(Gold, Light, glow * .50f);
            _wallet.rectTransform.localScale = Vector3.one * (1f + .055f * punch);
            _scan.enabled = _scanCannon;
            if (_scanCannon)
            {
                _scan.color = Alpha(Cyan, 1f - progress);
                _scan.rectTransform.anchoredPosition = new Vector2(0f, Mathf.Lerp(-77f, 92f, progress));
                _cannonSegments[_model.Level - 1].color = Color.Lerp(Cyan, Light, glow);
            }
        }

        private void ClearPurchase()
        {
            _activeOffer?.DrawPurchase(0f, 0f);
            _activeOffer = null;
            _purchaseTime = 0f;
            _scanCannon = false;
            _scan.enabled = false;
            _scan.rectTransform.anchoredPosition = Vector2.zero;
            _wallet.color = Gold;
            _wallet.rectTransform.localScale = Vector3.one;
            Fill(_cannonSegments, _model.Level, Cyan);
        }

        private void OnDisable()
        {
            ClearPurchase();
            _idleTime = 0f;
            _modelRoot.anchoredPosition = _modelOrigin;
        }

        private static string Rate(float value) => value.ToString("0.#", CultureInfo.InvariantCulture);

        private static Color Alpha(Color color, float value) => new Color(color.r, color.g, color.b, value);

        private static void Fill(Image[] segments, int active, Color accent)
        {
            for (int i = 0; i < segments.Length; i++)
                segments[i].color = i < active ? accent : Socket;
        }
    }
}
