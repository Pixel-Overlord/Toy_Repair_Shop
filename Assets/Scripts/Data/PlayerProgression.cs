namespace ToyRepairShop.Data
{
    /// <summary>Maps the player's coin total to the level that gates toys (ToyData.UnlockLevel).</summary>
    public static class PlayerProgression
    {
        // Coins needed to reach level 1, 2, 3...
        private static readonly int[] LevelThresholds = { 0, 150, 400 };

        public static int LevelForCoins(int coins)
        {
            int level = 1;
            while (level < LevelThresholds.Length && coins >= LevelThresholds[level])
            {
                level++;
            }

            return level;
        }
    }
}