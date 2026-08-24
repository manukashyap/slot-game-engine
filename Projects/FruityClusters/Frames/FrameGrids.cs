namespace FruityClusters.Frames
{
    public class FrameGrids
    {
        public int[][] DisplayGrid { get; set; } = null!;
        public int[][] WinCells {  get; set; } = null!;
        public int[][] Overlay {  get; set; } = null!;
        public int[][] MultiplierValues {  get; set; } = null!;
        public int[][] SymbolWinValues { get; set; } = null!;
        public int[][] WinMultiplierValues { get; set; } = null!;
        public int CumulativeWin {  get; set; }
        public bool CascadeContinue { get; set; }
        public bool CascadeEnd { get; set; }
        public int FreeSpinsTotalWin { get; set; }
        public int FreeSpinsLeft { get; set; }
        public int FreeSpinsAwarded { get; set; }
        public int FreeSpinsAdded { get; set; }
    }
}
