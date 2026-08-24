using AmazonianTrail.FreeSpins;
using SlotsHelper.PayIdentification;

namespace AmazonianTrail.Round
{
    public class RoundResult
    {
        public int TotalWin { get; set; }
        public int Bet { get; set; }
        public int WaysPayAmount { get; set; }
        public int ScattePayAmount { get; set; }
        public bool isFreeSpin { get; set; }
        public int FreeSpinsAwarded { get; set; }
        public int FreeSpinsPlayed { get; set; }
        public int FreeSpinLeft { get; set; }
        public int multiplier { get; set; }
        public int FreeSpinTotalWin { get; set; }
        public int[][] SymbolWinValues { get; set; } = null!;
        public int[][] WinMultiplierValues { get; set; } = null!;
        public int[] NumRows { get; set; } = null!;
        public bool InitialSpin {  get; set; }
        public bool FinalScreen{  get; set; }
        public RoundMode Mode { get; set; }
        public WaysPaysResult Ways { get; set; }
        public bool CascadeEnd { get; set; }
        public int[] MSWeights { get; set; } = null!;
        public bool CascadeContinue { get; set; }
        public int CascadeCount { get; set; }
        public List<int>[] ReelStrips { get; set; } = null!;
        public int[][] ReelWindow { get; set; } = null!;
        public int MysteryReplacer { get; set; }
        public int[] Stops { get; set; } = null!;
        public int HorizontalStop { get; set; }
        public int[][] WinReelWindow { get; set; } = null!;
        public int[][] SymbolSizeWindow { get; set; } = null!;
        public int[][] FrameWindow { get; set; } = null!;
        public int[][] DisplayFrame { get; set; } = null!;
        public bool claw {  get; set; }
        public List<int> HorizontalReel {  get; set; } = null!;
        public int[] HorizontalReelDisplay { get; set; } = null!;
        public int[] HorizontalWinCells { get; set; } = null!;
        public int[][] SymbolWaysPays { get; set; } = null!;
        public int TotalKittyCount { get; set; }
        public FreeSpinsResult? FreeSpinsResult { get; set; }
    }
}
