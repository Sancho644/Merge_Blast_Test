using System;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MergeBlast
{
    public sealed class GameFlowController : MonoBehaviour
    {
        public enum Page { Start, Battle, Results, Meta }

        [SerializeField] private BattleController _battle;
        [SerializeField] private ProgressionConfig _config;
        [SerializeField] private DifficultyConfig _difficulty;
        [SerializeField] private Button _fireRateUpgrade;
        [SerializeField] private TextMeshProUGUI _fireRateOffer;
        [SerializeField] private CannonAppearance _appearance;
        [SerializeField] private BattleHud _battleHud;
        [SerializeField] private GameObject _startScreen;
        [SerializeField] private GameObject _resultsScreen;
        [SerializeField] private GameObject _metaScreen;
        [SerializeField] private Button _play;
        [SerializeField] private Button _continue;
        [SerializeField] private Button _restart;
        [SerializeField] private Button _playAgain;
        [SerializeField] private Button _cannonUpgrade;
        [SerializeField] private Button _ricochetUpgrade;
        [SerializeField] private TextMeshProUGUI _startProgress;
        [SerializeField] private TextMeshProUGUI _resultTitle;
        [SerializeField] private TextMeshProUGUI _resultSummary;
        [SerializeField] private TextMeshProUGUI _metaProgress;
        [SerializeField] private TextMeshProUGUI _cannonOffer;
        [SerializeField] private TextMeshProUGUI _ricochetOffer;

        private PlayerProgression _progress;
        private bool _firstBattle = true;
        private bool _focused = true;
        private bool _appPaused;

        public Page CurrentPage { get; private set; }
        public int Wallet => _progress.Wallet;
        public int CannonLevel => _progress.Cannon.Level;
        public int FireRateLevel => _progress.FireRateLevel;
        public int NextDifficultyLevel => _difficulty.LevelFor(CannonLevel, FireRateLevel, RicochetLevel);
        public int RicochetLevel => _progress.RicochetLevel;
        public BattleResult LastResult { get; private set; }

        private void Awake()
        {
            _progress = new PlayerProgression(_config);
            _appearance.Show(_progress.Cannon);
            _startProgress.SetText($"WALLET  {Wallet}     CANNON  T{CannonLevel}");
            Show(Page.Start);
        }

        private void OnEnable()
        {
            _battle.Finished += OnBattleFinished;
            _play.onClick.AddListener(Play);
            _restart.onClick.AddListener(Restart);
            _continue.onClick.AddListener(Continue);
            _playAgain.onClick.AddListener(PlayAgain);
            _cannonUpgrade.onClick.AddListener(BuyCannon);
            _fireRateUpgrade.onClick.AddListener(BuyFireRate);
            _ricochetUpgrade.onClick.AddListener(BuyRicochet);
        }

        private void OnDisable()
        {
            _battle.Finished -= OnBattleFinished;
            _play.onClick.RemoveListener(Play);
            _restart.onClick.RemoveListener(Restart);
            _continue.onClick.RemoveListener(Continue);
            _playAgain.onClick.RemoveListener(PlayAgain);
            _cannonUpgrade.onClick.RemoveListener(BuyCannon);
            _fireRateUpgrade.onClick.RemoveListener(BuyFireRate);
            _ricochetUpgrade.onClick.RemoveListener(BuyRicochet);
        }

        private void Play() => TryStart(Page.Start);
        private void Restart() => TryStart(Page.Results);
        private void PlayAgain() => TryStart(Page.Meta);

        private void TryStart(Page from)
        {
            if (CurrentPage != from)
                return;

            Show(Page.Battle);
            _battleHud.ShowFirstBattleHints(_firstBattle);
            _firstBattle = false;
            _appearance.Show(_progress.Cannon);
            int difficulty = NextDifficultyLevel;
            _battle.StartBattle(_progress.Cannon, _progress.FireRate.ShotsPerSecond, RicochetLevel,
                difficulty, _difficulty.GetTier(difficulty));
            UpdateSuspension();
        }

        private void OnBattleFinished(BattleResult result)
        {
            if (CurrentPage != Page.Battle || !_progress.Credit(result))
                return;

            LastResult = result;
            _resultTitle.SetText(result.Outcome == BattleOutcome.Victory ? "VICTORY" : "DEFEAT");
            _resultSummary.SetText(
                $"SURVIVED  {FormatTime(result.SurvivalTime)}\n" +
                $"BATTLE COINS  {result.EarnedCoins}\nVICTORY BONUS  {result.VictoryBonus}\n" +
                $"TOTAL REWARD  {result.TotalReward}");
            Show(Page.Results);
        }

        private void Continue()
        {
            if (CurrentPage != Page.Results)
                return;

            RefreshMeta();
            Show(Page.Meta);
        }

        private void BuyCannon()
        {
            if (CurrentPage != Page.Meta || !_progress.BuyCannon())
                return;

            _appearance.Show(_progress.Cannon);
            RefreshMeta();
        }

        private void BuyFireRate()
        {
            if (CurrentPage == Page.Meta && _progress.BuyFireRate())
                RefreshMeta();
        }

        private void BuyRicochet()
        {
            if (CurrentPage == Page.Meta && _progress.BuyRicochet())
                RefreshMeta();
        }

        private void RefreshMeta()
        {
            var cannon = _progress.Cannon;
            _metaProgress.SetText(FormattableString.Invariant(
                $"WALLET  {Wallet}\nCANNON  T{cannon.Level}  /  {_config.CannonLevels.Count}\nDAMAGE  {cannon.Damage}    FIRE RATE  L{FireRateLevel}  ({_progress.FireRate.ShotsPerSecond:0.#}/s)\nRICOCHET  {RicochetLevel}/{_config.RicochetLevels.Count}  {RicochetSegment(1)} {RicochetSegment(2)}    NEXT WAVE  {NextDifficultyLevel}"));
            var cannonState = _progress.CannonState;
            _cannonOffer.SetText(_progress.NextCannon is { } next ? FormattableString.Invariant(
                $"T{next.Level}  ·  {next.Damage} DMG\n{next.UpgradeCost} COINS  ·  {Describe(cannonState)}") : "MAX");
            _cannonUpgrade.interactable = cannonState == PlayerProgression.PurchaseState.Affordable;
            var fireRateState = _progress.FireRateState;
            _fireRateOffer.SetText(_progress.NextFireRate is { } rate ? FormattableString.Invariant(
                $"L{FireRateLevel + 1}  ·  {rate.ShotsPerSecond:0.#}/s\n{rate.UpgradeCost} COINS  ·  {Describe(fireRateState)}") : "MAX");
            _fireRateUpgrade.interactable = fireRateState == PlayerProgression.PurchaseState.Affordable;
            var ricochetState = _progress.RicochetState;
            _ricochetOffer.SetText(_progress.NextRicochet is { } bounce ?
                $"REFLECTIONS  {bounce.Level}  ·  CANNON T{bounce.RequiredCannonLevel}\n{bounce.Price} COINS  ·  {Describe(ricochetState)}" : "MAX");
            _ricochetUpgrade.interactable = ricochetState == PlayerProgression.PurchaseState.Affordable;
        }

        private string RicochetSegment(int level)
        {
            string label = level == 1 ? "I" : "II";
            return RicochetLevel >= level ? $"<color=#00D8F4>[{label}]</color>" : $"<color=#8291AE>[{label}]</color>";
        }

        private static string Describe(PlayerProgression.PurchaseState state) => state switch
        {
            PlayerProgression.PurchaseState.Affordable => "Affordable",
            PlayerProgression.PurchaseState.NotEnoughCoins => "Not enough coins",
            PlayerProgression.PurchaseState.Locked => "Locked",
            _ => "MAX"
        };

        private void Show(Page page)
        {
            CurrentPage = page;
            _startScreen.SetActive(page == Page.Start);
            _battleHud.gameObject.SetActive(page == Page.Battle);
            _resultsScreen.SetActive(page == Page.Results);
            _metaScreen.SetActive(page == Page.Meta);
        }

        private void OnApplicationFocus(bool focused)
        {
            _focused = focused;
            UpdateSuspension();
        }

        private void OnApplicationPause(bool paused)
        {
            _appPaused = paused;
            UpdateSuspension();
        }

        private void UpdateSuspension()
        {
            if (CurrentPage == Page.Battle)
                _battle.SetSuspended(!_focused || _appPaused);
        }

        internal static string FormatTime(double seconds)
        {
            int whole = (int)Math.Max(0d, Math.Floor(seconds));
            return string.Format(CultureInfo.InvariantCulture, "{0:00}:{1:00}", whole / 60, whole % 60);
        }
    }
}
