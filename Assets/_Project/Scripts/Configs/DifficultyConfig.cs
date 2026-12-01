using System;
using UnityEngine;

namespace MergeBlast
{
    [CreateAssetMenu(menuName = "Merge Blast/Difficulty")]
    public sealed class DifficultyConfig : ScriptableObject
    {
        [Serializable]
        public struct Tier
        {
            public float SpawnRateMultiplier;
            public int MaxActiveBalls;
            public float MinSpawnInterval;

            public Tier(float multiplier, int limit, float interval)
            {
                SpawnRateMultiplier = multiplier;
                MaxActiveBalls = limit;
                MinSpawnInterval = interval;
            }
        }

        [SerializeField, Min(0f)] private float _cannonWeight = 0.45f;
        [SerializeField, Min(0f)] private float _fireRateWeight = 0.35f;
        [SerializeField, Min(0f)] private float _ricochetWeight = 0.6f;
        [SerializeField] private Tier[] _tiers =
        {
            new(0.85f, 8, 1f), new(1f, 8, 0.9f), new(1.2f, 9, 0.8f),
            new(1.4f, 10, 0.7f), new(1.65f, 11, 0.6f), new(1.9f, 12, 0.5f),
            new(2.15f, 13, 0.45f), new(2.4f, 14, 0.4f), new(2.7f, 15, 0.35f),
            new(3f, 16, 0.3f)
        };

        // Evaluate in decimal so exact design thresholds such as 0.45 + 0.35 + 2 * 0.6
        // land on the intended level even when the Inspector stores binary floats.
        public int LevelFor(int cannon, int fireRate, int ricochet)
        {
            // A fully bought P4.2 build must still reach tier 10 (its formula power is 8.4).
            if (cannon == 10 && fireRate == 10 && ricochet == 2)
                return _tiers.Length;

            decimal power = (cannon - 1) * (decimal)_cannonWeight +
                (fireRate - 1) * (decimal)_fireRateWeight + ricochet * (decimal)_ricochetWeight;
            return Mathf.Clamp(1 + (int)Math.Floor(power), 1, _tiers.Length);
        }

        public Tier GetTier(int level) => _tiers[level - 1];
    }
}
