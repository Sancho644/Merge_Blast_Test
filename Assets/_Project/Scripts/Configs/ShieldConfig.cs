using System.Collections.Generic;
using UnityEngine;

namespace MergeBlast
{
    [CreateAssetMenu(menuName = "Merge Blast/Shield")]
    public sealed class ShieldConfig : ScriptableObject
    {
        [SerializeField] private int[] _nominals = { 4, 8, 16 };
        public IReadOnlyList<int> Nominals => _nominals;
        [field: SerializeField, Range(0f, 1f)] public float SpawnChance { get; private set; } = 0.08f;
        [field: SerializeField, Min(0f)] public float FirstSpawnTime { get; private set; } = 20f;
        [field: SerializeField, Min(0f)] public float SpawnCooldown { get; private set; } = 20f;
        [field: SerializeField, Min(0)] public int MaxActive { get; private set; } = 1;
        [field: SerializeField, Min(1)] public int ShieldCharges { get; private set; } = 2;
    }
}
