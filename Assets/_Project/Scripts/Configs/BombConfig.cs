using System.Collections.Generic;
using UnityEngine;

namespace MergeBlast
{
    [CreateAssetMenu(menuName = "Merge Blast/Bomb")]
    public sealed class BombConfig : ScriptableObject
    {
        [SerializeField] private int[] _nominals = { 4, 8, 16 };

        public IReadOnlyList<int> Nominals => _nominals;
        [field: SerializeField, Range(0f, 1f)] public float SpawnChance { get; private set; } = 0.05f;
        [field: SerializeField] public float FirstSpawnTime { get; private set; } = 10f;
        [field: SerializeField] public float SpawnCooldown { get; private set; } = 8f;
        [field: SerializeField] public float Duration { get; private set; } = 5f;
        [field: SerializeField, Min(1f)] public float TapRadiusMultiplier { get; private set; } = 1.75f;
        [field: SerializeField, Min(0f)] public float TapDuration { get; private set; } = 0.4f;
        [field: SerializeField, Min(0f)] public float BombTapDragThresholdDp { get; private set; } = 125f;
    }
}
