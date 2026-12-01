using System;

namespace MergeBlast
{
    public sealed class BattleSession
    {
        private readonly float _invulnerabilityDuration;
        private readonly int _victoryBonus;
        private float _invulnerableUntil;

        public BattleSession(BattleConfig config, int difficultyLevel)
        {
            DifficultyLevel = difficultyLevel;
            Hearts = config.Hearts;
            _invulnerabilityDuration = config.InvulnerabilityDuration;
            _victoryBonus = config.VictoryBonus;
            Duration = config.Duration;
        }

        public Guid Id { get; } = Guid.NewGuid();
        public int DifficultyLevel { get; }
        public double Duration { get; }
        public double Elapsed { get; private set; }
        public double Remaining => Duration - Elapsed;
        public BattleResult Result { get; private set; }
        public int Hearts { get; private set; }
        public int ShieldCharges { get; private set; }
        public int EarnedCoins { get; private set; }
        public bool IsActive { get; private set; } = true;
        internal bool IsSuspended { get; set; }
        public int DestroyedBalls { get; private set; }
        public int Merges { get; private set; }
        public int Overloads { get; private set; }
        public int BombsDetonated { get; private set; }
        public int BombsMissed { get; private set; }

        internal void SetElapsed(double elapsed) => Elapsed = Math.Clamp(elapsed, 0d, Duration);
        internal void RecordDestroyedBall() => DestroyedBalls++;
        internal void RecordMerge() => Merges++;
        internal void RecordOverload() => Overloads++;
        internal void RecordBombDetonation() => BombsDetonated++;
        internal void RecordBombMiss() => BombsMissed++;

        internal BattleResult TryFinish()
        {
            if (Result != null || (Hearts > 0 && (!IsActive || Remaining > 0d)))
                return null;

            var outcome = Hearts == 0 ? BattleOutcome.Defeat : BattleOutcome.Victory;
            Result = new BattleResult(this, outcome, outcome == BattleOutcome.Victory ? _victoryBonus : 0);
            End();
            return Result;
        }

        public bool IsInvulnerableAt(float time) => IsActive && time < _invulnerableUntil;

        internal void RestoreShield(int charges)
        {
            if (IsActive)
                ShieldCharges = charges;
        }

        internal bool TryTakeContact(float time, out bool absorbed)
        {
            absorbed = false;
            if (!IsActive || IsInvulnerableAt(time))
                return false;
            if (ShieldCharges == 0)
                return TryLoseHeart(time);

            ShieldCharges--;
            _invulnerableUntil = time + _invulnerabilityDuration;
            absorbed = true;
            return true;
        }

        public bool TryLoseHeart(float time, bool ignoreInvulnerability = false)
        {
            if (!IsActive || (!ignoreInvulnerability && IsInvulnerableAt(time)))
                return false;

            Hearts--;
            _invulnerableUntil = time + _invulnerabilityDuration;
            if (Hearts == 0)
                End();

            return true;
        }

        public bool AddReward(int amount)
        {
            if (!IsActive || amount <= 0)
                return false;

            EarnedCoins += amount;
            return true;
        }

        public void End()
        {
            IsActive = false;
            IsSuspended = false;
            ShieldCharges = 0;
        }
    }
}
