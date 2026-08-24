
using FruityClusters.FreeSpins;
using SlotsHelper.PayIdentification;

namespace FruityClusters.Round
{
    public class RoundResult
    {
        public int TotalWin {  get; set; }
        public int Bet { get; set; }
        public int ClusterPayAmount { get; set; }
        public int ScattePayAmount { get; set; }
        public bool isFreeSpin { get; set; }
        public int FreeSpinsAwarded { get; set; }
        public int FreeSpinsPlayed { get; set; }
        public int FreeSpinLeft { get; set; }
        public int FreeSpinTotalWin { get; set; }
        public int[][] SymbolWinValues { get; set; } = null!;
        public int[][] WinMultiplierValues { get; set; } = null!;
        public RoundMode Mode { get; set; }
        public ClusterPayResult Clusters { get; set; }
        public bool CascadeEnd { get; set; }
        public int[] MSWeights { get; set; } = null!;
        public bool CascadeContinue { get; set; }
        public int CascadeCount { get; set; }
        public List<int>[] ReelStrips {  get; set; } = null!;
        public int[][] ReelWindow { get; set; } = null!;
        public int MysteryReplacer { get; set; }
        public int[] Stops {  get; set; } = null!;
        public int[][] WinReelWindow { get; set; } = null!;
        public int[][] LockReelWindow {  get; set; } = null!;
        public int[][] VisitCount { get; set; } = null!;
        public int[][] SymbolClusterPays { get; set; } = null!;
        public FreeSpinsResult? FreeSpinsResult { get; set; }
    }
}
