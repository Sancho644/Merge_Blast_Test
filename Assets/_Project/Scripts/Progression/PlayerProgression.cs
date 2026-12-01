using System;
using System.Collections.Generic;

namespace MergeBlast
{
    internal sealed class PlayerProgression
    {
        public enum PurchaseState { Affordable, NotEnoughCoins, Locked, Max }

        private readonly ProgressionConfig _config;
        private readonly HashSet<Guid> _creditedBattles = new();
        private int _cannonIndex;
        private int _ricochetIndex;
        private int _fireRateIndex;

        public PlayerProgression(ProgressionConfig config) => _config = config;

        public int Wallet { get; private set; }
        public CannonLevelData Cannon => _config.CannonLevels[_cannonIndex];
        public int FireRateLevel => _fireRateIndex + 1;
        public FireRateLevelData FireRate => _config.FireRateLevels[_fireRateIndex];
        public FireRateLevelData? NextFireRate => FireRateLevel < _config.FireRateLevels.Count ?
            _config.FireRateLevels[FireRateLevel] : null;
        public PurchaseState FireRateState => NextFireRate is { } level ? Affordability(level.UpgradeCost) : PurchaseState.Max;
        public int RicochetLevel => _ricochetIndex == 0 ? 0 : _config.RicochetLevels[_ricochetIndex - 1].Level;
        public CannonLevelData? NextCannon => _cannonIndex + 1 < _config.CannonLevels.Count ?
            _config.CannonLevels[_cannonIndex + 1] : null;
        public RicochetData? NextRicochet => _ricochetIndex < _config.RicochetLevels.Count ?
            _config.RicochetLevels[_ricochetIndex] : null;

        public PurchaseState CannonState => NextCannon is { } level ? Affordability(level.UpgradeCost) : PurchaseState.Max;
        public PurchaseState RicochetState
        {
            get
            {
                if (NextRicochet is not { } level)
                    return PurchaseState.Max;
                return Cannon.Level < level.RequiredCannonLevel ? PurchaseState.Locked : Affordability(level.Price);
            }
        }

        private PurchaseState Affordability(int price) =>
            Wallet >= price ? PurchaseState.Affordable : PurchaseState.NotEnoughCoins;

        public bool Credit(BattleResult result)
        {
            if (result == null || !_creditedBattles.Add(result.BattleId))
                return false;
            Wallet += result.TotalReward;
            return true;
        }

        public bool BuyCannon()
        {
            if (NextCannon is not { } level || Affordability(level.UpgradeCost) != PurchaseState.Affordable)
                return false;
            Wallet -= level.UpgradeCost;
            _cannonIndex++;
            return true;
        }

        public bool BuyFireRate()
        {
            if (NextFireRate is not { } level || FireRateState != PurchaseState.Affordable)
                return false;
            Wallet -= level.UpgradeCost;
            _fireRateIndex++;
            return true;
        }

        public bool BuyRicochet()
        {
            if (NextRicochet is not { } level || RicochetState != PurchaseState.Affordable)
                return false;
            Wallet -= level.Price;
            _ricochetIndex++;
            return true;
        }
    }
}
