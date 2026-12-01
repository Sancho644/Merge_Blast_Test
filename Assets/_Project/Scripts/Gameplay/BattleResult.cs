using System;

namespace MergeBlast
{
    public enum BattleOutcome { Victory, Defeat }

    public sealed class BattleResult
    {
        internal BattleResult(BattleSession session, BattleOutcome outcome, int victoryBonus)
        {
            BattleId = session.Id;
            Outcome = outcome;
            SurvivalTime = session.Elapsed;
            EarnedCoins = session.EarnedCoins;
            VictoryBonus = victoryBonus;
            DestroyedBalls = session.DestroyedBalls;
            Merges = session.Merges;
            Overloads = session.Overloads;
            BombsDetonated = session.BombsDetonated;
            BombsMissed = session.BombsMissed;
        }

        public Guid BattleId { get; }
        public BattleOutcome Outcome { get; }
        public double SurvivalTime { get; }
        public int EarnedCoins { get; }
        public int VictoryBonus { get; }
        public int TotalReward => EarnedCoins + VictoryBonus;
        public int DestroyedBalls { get; }
        public int Merges { get; }
        public int Overloads { get; }
        public int BombsDetonated { get; }
        public int BombsMissed { get; }
    }
}
