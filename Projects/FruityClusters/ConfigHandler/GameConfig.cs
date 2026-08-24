namespace FruityClusters.ConfigHandler
{
    public class GameConfig
    {
        public enum Symbols
        {
            WD, H1, H2, H3, H4, L1, L2, L3, L4, SC, MS
        }
        public bool isCascadeGame { get; } = true;
        public int NumReels { get; } = 6;
        public int[] NumRows { get; } = { 6, 6, 6, 6, 6, 6 };
        public int NumSymbols { get; } = 11;
        public int NumLines { get; } = 0;
        public int TotalBet { get; } = 20;
        public int MysterySymbol => (int)Symbols.MS;
        public int WildSymbol => (int)Symbols.WD;
        public int ScatterSymbol => (int)Symbols.SC;
        public int FirstPayingSymbol => (int)Symbols.H1;
        public int LastPayingSymbol => (int)Symbols.L4;
        public int GetSymbolId(int offset) => (int)Symbols.H1 + offset;

        public int ClusterMinSize { get; } = 5;
        public int ClusterMaxSize { get; } = 12;
        public int TotalGridIndices { get; } = 36;
        public int ScatterTriggerThreshold { get; } = 5;
        public int BaseFreeSpinsAwarded { get; } = 10;
        public int ExtraSpinsPerScatterAboveThreshold { get; } = 2;
        public int RetriggerThreshold { get; } = 1;
        public int[] MultiplierGrowthController { get; } = { 1, 1 };
        public int SpinThreshold { get; } = 5;
        public int LowWinRewardThreshold { get; } = 5;
        public int MultiplierControlWinthreshold { get; } = 50;
        public int HighWinRewardThreshold { get; } = 20;
        public int LockReelThreshold { get; } = 5;
        public int BuyBonusLockReelThreshold { get; } = 7;
        public int MaxMultiplier { get; } = 128;
        public bool WinCapActive { get; } = true;
        public int WinThresholdMultiplier { get; } = 5000;
        public int[][] Lines { get; } = Array.Empty<int[]>();
        public int[,] SymbolPays { get; } = new int[9, 13]
        {
             {     0,  0,  0,  0,  0,  30,  40,  60, 100, 200,  300,  400, 1000 }, // H1
             {     0,  0,  0,  0,  0,  20,  30,  40,  80, 160,  200,  300,  800 }, // H2
             {     0,  0,  0,  0,  0,  16,  20,  30,  40, 120,  160,  200,  600 }, // H3
             {     0,  0,  0,  0,  0,  12,  16,  20,  30, 100,  120,  160,  500 }, // H4
             {     0,  0,  0,  0,  0,  10,  12,  16,  20,  80,  100,  120,  400 }, // L1
             {     0,  0,  0,  0,  0,   8,  10,  12,  16,  60,   80,  100,  300 }, // L2
             {     0,  0,  0,  0,  0,   6,   8,  10,  12,  40,   60,   80,  200 }, // L3
             {     0,  0,  0,  0,  0,   4,   6,   8,  10,  20,   40,   60,  100 }, // L4
             {     0,  0,  0,  0,  0,   0,   0,   0,   0,   0,    0,    0,    0 }, // SC
        };
    }
}
