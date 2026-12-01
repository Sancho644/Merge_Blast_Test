using System;
using System.Collections.Generic;
using UnityEngine;

namespace MergeBlast
{
    [Serializable]
    public struct CannonLevelData
    {
        public int Level;
        public int UpgradeCost;
        public int Damage;
        public int MaxAvailableBounces;
        public Sprite Visual;

        internal Sprite[] LocalFiringFrames => Visual ? Array.Empty<Sprite>() : CraftPixArt.Turret(Level);

        public CannonLevelData(int level, int upgradeCost, int damage, int maxAvailableBounces)
        {
            Level = level;
            UpgradeCost = upgradeCost;
            Damage = damage;
            MaxAvailableBounces = maxAvailableBounces;
            Visual = null;
        }
    }

    [Serializable]
    public struct FireRateLevelData
    {
        public float ShotsPerSecond;
        public int UpgradeCost;

        public FireRateLevelData(float shotsPerSecond, int upgradeCost)
        {
            ShotsPerSecond = shotsPerSecond;
            UpgradeCost = upgradeCost;
        }
    }

    [Serializable]
    public struct RicochetData
    {
        public int Level;
        public int RequiredCannonLevel;
        public int Price;

        public RicochetData(int level, int requiredCannonLevel, int price)
        {
            Level = level;
            RequiredCannonLevel = requiredCannonLevel;
            Price = price;
        }
    }

    [CreateAssetMenu(menuName = "Merge Blast/Progression")]
    public sealed class ProgressionConfig : ScriptableObject
    {
        [SerializeField] private CannonLevelData[] _cannonLevels =
        {
            new(1, 0, 1, 0),
            new(2, 50, 2, 0),
            new(3, 75, 2, 0),
            new(4, 100, 3, 0),
            new(5, 125, 3, 1),
            new(6, 150, 4, 1),
            new(7, 175, 4, 1),
            new(8, 200, 5, 1),
            new(9, 250, 5, 1),
            new(10, 300, 6, 2)
        };
        [SerializeField] private FireRateLevelData[] _fireRateLevels =
        {
            new(2.5f, 0), new(3f, 30), new(3.5f, 45), new(4f, 60), new(4.5f, 80),
            new(5f, 100), new(5.5f, 125), new(6f, 150), new(6.5f, 200), new(7f, 250)
        };
        [SerializeField] private RicochetData[] _ricochetLevels =
        {
            new(1, 5, 50),
            new(2, 10, 100)
        };

        public IReadOnlyList<CannonLevelData> CannonLevels => _cannonLevels;
        public IReadOnlyList<FireRateLevelData> FireRateLevels => _fireRateLevels;
        public IReadOnlyList<RicochetData> RicochetLevels => _ricochetLevels;
    }
}
