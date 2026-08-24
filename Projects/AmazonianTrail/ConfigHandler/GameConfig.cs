using System;
using System.Collections.Generic;
using System.Text;

namespace AmazonianTrail.ConfigHandler
{
    public class GameConfig
    {
        public enum Symbols
        {
            WD, H1, H2, H3, H4, H5,  L1, L2, L3, L4, L5, L6, SC, MS
        }
        public bool isCascadeGame { get; } = true;
        public int NumReels { get; } = 6;
        public int[] StartingNumRows { get; } = { 5, 5, 5, 5, 5, 5 };
        public int[] ReelHeightWeights { get; } = { 0, 0, 30, 5, 2, 1 };
        public int[] ReelHeightWeightsFG { get; } = { 0, 0, 60, 10, 2, 1 };
        public int[] FrameWeight { get; } = { 2, 1 };
        public int KittyMultiplier { get; } = 2;
        public int[][] OneSymbolReelPattern { get; } = new int[][]
        {
            new[]{5},
        };
        public int[][] TwoSymbolReelPattern { get; } = new int[][]
        {
            new[]{3,2},
            new[]{2,3},
            new[]{4,1},
            new[]{1,4}
        };
        public int[][] ThreeSymbolReelPattern { get; } = new int[][]
        {
            new[]{2,2,1},
            new[]{2,1,2},
            new[]{1,2,2},
            new[]{3,1,1},
            new[]{1,3,1},
            new[]{1,1,3}
        };
        public int[][] FourSymbolReelPattern { get; } = new int[][]
        {
            new[]{1,1,1,2},
            new[]{1,1,2,1},
            new[]{1,2,1,1},
            new[]{2,1,1,1},
        };
        public int[][] FiveSymbolReelPattern { get; } = new int[][]
        {
            new[]{1,1,1,1,1},
        };
        public int[] KittyClawWeights_BG { get; } = { 15, 1 };
        public int[] KittyClawWeights_FG { get; } = { 2, 1 };
        public int NumSymbols { get; } = 14;
        public int NumLines { get; } = 0;
        public int TotalBet { get; } = 20;
        public int MysterySymbol => (int)Symbols.MS;
        public int WildSymbol => (int)Symbols.WD;
        public int ScatterSymbol => (int)Symbols.SC;
        public int FirstPayingSymbol => (int)Symbols.H1;
        public int LastPayingSymbol => (int)Symbols.L6;
        public int GetSymbolId(int offset) => (int)Symbols.H1 + offset;

        public int TotalGridIndices { get; } = 36;
        public int ScatterTriggerThreshold { get; } = 5;
        public int BaseFreeSpinsAwarded { get; } = 10;
        public int ExtraSpinsPerScatterAboveThreshold { get; } = 2;
        public int RetriggerThreshold { get; } = 1;
        public int[] MultiplierGrowthController { get; } = { 1, 1 };
        public int SpinThreshold { get; } = 5;
        public int LowWinRewardThreshold { get; } = 15;
        public int MultiplierControlWinthreshold { get; } = 50;
        public int HighWinRewardThreshold { get; } = 100;
        public int LockReelThreshold { get; } = 5;
        public int BuyBonusLockReelThreshold { get; } = 7;
        public bool WinCapActive { get; } = true;
        public int WinThresholdMultiplier { get; } = 5000;
        public int[][] Lines { get; } = Array.Empty<int[]>();
        public int[,] SymbolPays { get; } = new int[12, 7]
        {
            { 0, 0, 0, 50, 80, 100, 200 },
            { 0, 0, 0, 30, 50,  80, 120 },
            { 0, 0, 0, 15, 25,  40,  60 },
            { 0, 0, 0, 10, 12,  15,  20 },
            { 0, 0, 0,  8, 10,  12,  15 },
            { 0, 0, 0,  5,  8,  10,  12 },
            { 0, 0, 0,  3,  5,   8,  10 },
            { 0, 0, 0,  2,  3,   5,   8 },
            { 0, 0, 0,  2,  3,   5,   8 },
            { 0, 0, 0,  1,  2,   3,   4 },
            { 0, 0, 0,  1,  2,   3,   4 },
            { 0, 0, 0,  0,  0,   0,  50 },
        };
    }
}
