using System;

namespace KladSim.Models
{
    public class LevelSettings
    {
        public LevelSettings(int level, int cratesGoal, int timeLimit, int lives, bool specialCratesEnabled)
        {
            Level = level;
            CratesGoal = cratesGoal;
            TimeLimit = timeLimit;
            Lives = lives;
            SpecialCratesEnabled = specialCratesEnabled;
        }

        public int Level { get; }
        public int CratesGoal { get; }
        public int TimeLimit { get; }
        public int Lives { get; }
        public bool SpecialCratesEnabled { get; }

        public static LevelSettings ForLevel(int level)
        {
            if (level < 1) throw new ArgumentOutOfRangeException(nameof(level));

            return new LevelSettings(
                level,
                10 + 2 * (level - 1),
                Math.Max(30, 60 - 5 * (level - 1)),
                3,
                level >= 2);
        }
    }
}
