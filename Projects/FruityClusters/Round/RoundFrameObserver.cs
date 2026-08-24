using FruityClusters.ConfigHandler;
using FruityClusters.Frames;
using FruityClusters.FreeSpins;

namespace FruityClusters.Round
{
    public class RoundFrameObserver
    {
        private readonly List<FrameGrids> frames = new List<FrameGrids>();
        public IReadOnlyList<FrameGrids> Frames => frames;
        public void RecordFrames(RoundResult result, GameConfig config)
        {
            if (result.Mode == RoundMode.Base)
            {
                if (result.FreeSpinsResult == null)
                {
                    var frame = new FrameGrids
                    {
                        DisplayGrid = Clone(result.ReelWindow),
                        WinCells = Clone(result.WinReelWindow),
                        Overlay = Clone(result.LockReelWindow),
                        SymbolWinValues = Clone(result.SymbolWinValues),
                        CumulativeWin = result.TotalWin,
                        CascadeContinue = result.CascadeContinue,
                        CascadeEnd= result.CascadeEnd,
                    };
                    frames.Add(frame);
                }
                else
                {
                    var frame = new FrameGrids
                    {
                        DisplayGrid = Clone(result.ReelWindow),
                        WinCells = Clone(result.WinReelWindow),
                        Overlay = Clone(result.LockReelWindow),
                        SymbolWinValues = Clone(result.SymbolWinValues),
                        CumulativeWin = result.TotalWin,
                        CascadeContinue = result.CascadeContinue,
                        FreeSpinsAwarded = result.FreeSpinsResult.SpinsAwarded,
                        CascadeEnd=result.CascadeEnd
                    };
                    frames.Add(frame);
                }
            }
            else
            {
                if (result.FreeSpinsResult != null)
                {
                    var frame = new FrameGrids
                    {
                        DisplayGrid = Clone(result.ReelWindow),
                        WinCells = Clone(result.WinReelWindow),
                        Overlay = Clone(result.LockReelWindow),
                        SymbolWinValues = Clone(result.SymbolWinValues),
                        CumulativeWin = result.TotalWin,
                        CascadeContinue = result.CascadeContinue,
                        WinMultiplierValues = Clone(result.WinMultiplierValues),
                        FreeSpinsTotalWin = result.FreeSpinTotalWin,
                        FreeSpinsLeft = result.FreeSpinLeft,
                        FreeSpinsAdded = result.FreeSpinsResult.SpinsAdded,
                        CascadeEnd= result.CascadeEnd
                    };
                    frames.Add(frame);
                }
                else
                {
                    var frame = new FrameGrids
                    {
                        DisplayGrid = Clone(result.ReelWindow),
                        WinCells = Clone(result.WinReelWindow),
                        Overlay = Clone(result.LockReelWindow),
                        SymbolWinValues = Clone(result.SymbolWinValues),
                        CumulativeWin = result.TotalWin,
                        CascadeContinue = result.CascadeContinue,
                        WinMultiplierValues = Clone(result.WinMultiplierValues),
                        FreeSpinsTotalWin = result.FreeSpinTotalWin,
                        FreeSpinsLeft = result.FreeSpinLeft,
                        CascadeEnd= result.CascadeEnd
                    };
                    frames.Add(frame);
                }
            }
        }
        public void Reset()
        {
            frames.Clear();
        }
        static int[][] Clone(int[][] a)
        {
            var o = new int[a.Length][];
            for (int i = 0; i < a.Length; i++)
                o[i] = (int[])a[i].Clone();
            return o;
        }
    }
}
