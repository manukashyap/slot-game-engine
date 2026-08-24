using System;
using System.Collections.Generic;
using System.Text;

namespace AmazonianTrail.Frames
{
    public class FrameGrids
    {
        public int[][] DisplayGrid { get; set; } = null!;
        public int[][] WinCells { get; set; } = null!;
        public int[][] Overlay { get; set; } = null!;
        public int[][] SymbolWinValues { get; set; } = null!;
        public int[][] SymbolSizes { get; set; } = null!;
        public int[] HorizontalReel {  get; set; } = null!;
        public int[] HorizontalWinCells { get; set; } = null!;
        public bool claw {  get; set; }
        public int Multiplier { get; set; }
        public bool isFreeSpinRunning { get; set; }
        public bool isRetrigger { get; set; }
        public bool InitialSpin { get; set; }
        public int CumulativeWin { get; set; }
        public bool CascadeContinue { get; set; }
        public bool CascadeEnd { get; set; }
        public bool FinalScreen { get; set; }
        public int FreeSpinsTotalWin { get; set; }
        public int FreeSpinsLeft { get; set; }
        public int FreeSpinsAwarded { get; set; }
        public int FreeSpinsAdded { get; set; }
    }
}
