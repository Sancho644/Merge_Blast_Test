using System;
using UnityEngine;

namespace MergeBlast
{
    public static class CraftPixArt
    {
        internal const string ResourceRoot = "MergeBlast/CraftPix/";
        public const float TurretHeight = .86f;
        private static readonly Sprite[][] Turrets = new Sprite[10][];
        private static readonly Sprite[] Projectiles = new Sprite[3];
        private static bool _projectilesLoaded;
        private static Sprite[] _flash;
        private static Sprite[] _impact;
        private static Sprite _money;
        private static bool _moneyLoaded;

        internal static Sprite[] Turret(int level) => level is >= 1 and <= 10
            ? Turrets[level - 1] ??= Sequence($"Turrets/T{level}", 15)
            : Array.Empty<Sprite>();

        internal static Sprite[] Flash => _flash ??= Sequence("Shoot Fx", 15);
        internal static Sprite[] Impact => _impact ??= Sequence("Explosion 1", 20);

        internal static Sprite Projectile(int bounces)
        {
            if (!_projectilesLoaded)
            {
                for (int i = 0; i < Projectiles.Length; i++)
                    Projectiles[i] = Resources.Load<Sprite>(ResourceRoot + $"Projectile/Projectile{i + 1}");
                _projectilesLoaded = true;
            }
            return bounces >= 0 && bounces < Projectiles.Length ? Projectiles[bounces] : null;
        }

        internal static Sprite Money
        {
            get
            {
                if (!_moneyLoaded)
                {
                    _money = Resources.Load<Sprite>(ResourceRoot + "User Interfaces/MoneyIcon");
                    _moneyLoaded = true;
                }
                return _money;
            }
        }

        private static Sprite[] Sequence(string folder, int expected)
        {
            var frames = Resources.LoadAll<Sprite>(ResourceRoot + folder);
            if (frames.Length != expected)
                return Array.Empty<Sprite>();
            Array.Sort(frames, (left, right) => StringComparer.Ordinal.Compare(left.name, right.name));
            return frames;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            Array.Clear(Turrets, 0, Turrets.Length);
            Array.Clear(Projectiles, 0, Projectiles.Length);
            _flash = _impact = null;
            _money = null;
            _moneyLoaded = _projectilesLoaded = false;
        }
    }
}
