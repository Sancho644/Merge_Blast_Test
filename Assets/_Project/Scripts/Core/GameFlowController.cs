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

        [SerializeField] private ArcadeUi _arcade;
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
        [SerializeField] private StartPresentation _startPresentation;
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

            GameAudio.Play(GameAudio.Cue.Click);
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
                $"BATTLE COINS  {result.EarnedCoins}\nVICTORY BONUS  {result.VictoryBonus}");
            _arcade.ShowResult(result);
            Show(Page.Results);
            GameAudio.Play(result.Outcome == BattleOutcome.Victory ? GameAudio.Cue.Victory : GameAudio.Cue.Defeat);
        }

        private void Continue()
        {
            if (CurrentPage != Page.Results)
                return;

            GameAudio.Play(GameAudio.Cue.Click);
            RefreshMeta();
            Show(Page.Meta);
        }

        private void BuyCannon()
        {
            if (CurrentPage != Page.Meta || !_progress.BuyCannon())
                return;

            _appearance.Show(_progress.Cannon);
            RefreshMeta();
            GameAudio.Play(GameAudio.Cue.Click);
            GameAudio.Play(GameAudio.Cue.Purchase);
            _arcade.ConfirmPurchase(_cannonOffer);
        }

        private void BuyFireRate()
        {
            if (CurrentPage == Page.Meta && _progress.BuyFireRate())
            {
                RefreshMeta();
                GameAudio.Play(GameAudio.Cue.Click);
                GameAudio.Play(GameAudio.Cue.Purchase);
                _arcade.ConfirmPurchase(_fireRateOffer);
            }
        }

        private void BuyRicochet()
        {
            if (CurrentPage == Page.Meta && _progress.BuyRicochet())
            {
                RefreshMeta();
                GameAudio.Play(GameAudio.Cue.Click);
                GameAudio.Play(GameAudio.Cue.Purchase);
                _arcade.ConfirmPurchase(_ricochetOffer);
            }
        }

        private void RefreshMeta()
        {
            var cannon = _progress.Cannon;
            _arcade.ShowMeta(_progress);
            _metaProgress.SetText($"T{cannon.Level}  /  {_config.CannonLevels.Count}\n<color=#00D9FF>NEXT WAVE  {NextDifficultyLevel}</color>");
            var cannonState = _progress.CannonState;
            _cannonOffer.SetText(_progress.NextCannon is { } next ?
                $"T{cannon.Level}  ·  {cannon.Damage} <color=#32E6A1> > {next.Damage}</color> DMG\n{next.UpgradeCost} COINS  ·  {Describe(cannonState)}" :
                $"T{cannon.Level}  ·  {cannon.Damage} DMG\nMAX");
            _cannonUpgrade.interactable = cannonState == PlayerProgression.PurchaseState.Affordable;
            var fireRateState = _progress.FireRateState;
            string currentRate = _progress.FireRate.ShotsPerSecond.ToString("0.#", CultureInfo.InvariantCulture);
            string rateDescription = _progress.NextFireRate is { } rate ?
                $"L{FireRateLevel}  ·  {currentRate} <color=#00D9FF> > {rate.ShotsPerSecond.ToString("0.#", CultureInfo.InvariantCulture)}</color>/s\n{rate.UpgradeCost} COINS  ·  {Describe(fireRateState)}" :
                $"L{FireRateLevel}  ·  {currentRate}/s\nMAX";
            _fireRateOffer.SetText(rateDescription);
            _fireRateUpgrade.interactable = fireRateState == PlayerProgression.PurchaseState.Affordable;
            var ricochetState = _progress.RicochetState;
            _ricochetOffer.SetText(_progress.NextRicochet is { } bounce ?
                $"{RicochetLevel} <color=#AA60FF> > {bounce.Level}</color>  ·  CANNON T{bounce.RequiredCannonLevel}\n{bounce.Price} COINS  ·  {Describe(ricochetState)}" :
                $"{RicochetLevel} REFLECTIONS\nMAX");
            _ricochetUpgrade.interactable = ricochetState == PlayerProgression.PurchaseState.Affordable;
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
            if (CurrentPage == Page.Results && page != Page.Results)
                _arcade.LeaveResults();
            if (CurrentPage == Page.Meta && page != Page.Meta)
                _arcade.ClearPurchase();
            if (page == Page.Start)
            {
                _startPresentation.ShowProgress(CannonLevel, Wallet);
                _arcade.ShowStart(_progress.Cannon);
            }
            CurrentPage = page;
            GameAudio.SetBattleMusic(page == Page.Battle);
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
