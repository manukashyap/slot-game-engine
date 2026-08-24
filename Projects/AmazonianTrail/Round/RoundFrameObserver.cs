using AmazonianTrail.ConfigHandler;
using AmazonianTrail.Frames;

namespace AmazonianTrail.Round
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
                        HorizontalReel = Clone(result.HorizontalReelDisplay),
                        WinCells = Clone(result.WinReelWindow),
                        HorizontalWinCells = Clone(result.HorizontalWinCells),
                        Overlay =Clone(result.DisplayFrame),
                        SymbolSizes=Clone(result.SymbolSizeWindow),
                        SymbolWinValues = Clone(result.SymbolWinValues),
                        claw=result.claw,
                        InitialSpin=result.InitialSpin,
                        Multiplier=result.multiplier,
                        isFreeSpinRunning=false,
                        FinalScreen=result.FinalScreen,
                        CumulativeWin = result.TotalWin,
                        CascadeContinue = result.CascadeContinue,
                        CascadeEnd = result.CascadeEnd,
                    };
                    frames.Add(frame);
                }
                else
                {
                    var frame = new FrameGrids
                    {
                        DisplayGrid = Clone(result.ReelWindow),
                        HorizontalReel = Clone(result.HorizontalReelDisplay),
                        WinCells = Clone(result.WinReelWindow),
                        HorizontalWinCells = Clone(result.HorizontalWinCells),
                        SymbolWinValues = Clone(result.SymbolWinValues),
                        Overlay = Clone(result.DisplayFrame),
                        claw = result.claw,
                        SymbolSizes = Clone(result.SymbolSizeWindow),
                        Multiplier=result.multiplier,
                        InitialSpin= result.InitialSpin,
                        FinalScreen = result.FinalScreen,
                        CumulativeWin = result.TotalWin,
                        CascadeContinue = result.CascadeContinue,
                        isFreeSpinRunning= false,
                        FreeSpinsAwarded = result.FreeSpinsResult.SpinsAwarded,
                        CascadeEnd = result.CascadeEnd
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
                        HorizontalReel = Clone(result.HorizontalReelDisplay),
                        WinCells = Clone(result.WinReelWindow),
                        HorizontalWinCells = Clone(result.HorizontalWinCells),
                        Overlay = Clone(result.DisplayFrame),
                        SymbolSizes = Clone(result.SymbolSizeWindow),
                        SymbolWinValues = Clone(result.SymbolWinValues),
                        claw = result.claw,
                        CumulativeWin = result.TotalWin,
                        Multiplier=result.multiplier,
                        InitialSpin = result.InitialSpin,
                        FinalScreen= result.FinalScreen,
                        CascadeContinue = result.CascadeContinue,
                        isFreeSpinRunning=true,
                        isRetrigger=true,
                        FreeSpinsTotalWin = result.FreeSpinTotalWin,
                        FreeSpinsLeft = result.FreeSpinLeft,
                        FreeSpinsAdded = result.FreeSpinsResult.SpinsAdded,
                        CascadeEnd = result.CascadeEnd
                    };
                    frames.Add(frame);
                }
                else
                {
                    var frame = new FrameGrids
                    {
                        DisplayGrid = Clone(result.ReelWindow),
                        HorizontalReel = Clone(result.HorizontalReelDisplay),
                        WinCells = Clone(result.WinReelWindow),
                        HorizontalWinCells = Clone(result.HorizontalWinCells),
                        Overlay = Clone(result.DisplayFrame),
                        SymbolSizes = Clone(result.SymbolSizeWindow),
                        SymbolWinValues = Clone(result.SymbolWinValues),
                        claw = result.claw,
                        CumulativeWin = result.TotalWin,
                        Multiplier=result.multiplier,
                        InitialSpin= result.InitialSpin,
                        FinalScreen = result.FinalScreen,
                        isFreeSpinRunning= true,
                        isRetrigger=false,
                        CascadeContinue = result.CascadeContinue,
                        FreeSpinsTotalWin = result.FreeSpinTotalWin,
                        FreeSpinsLeft = result.FreeSpinLeft,
                        CascadeEnd = result.CascadeEnd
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
        static int[] Clone(int[] a) => a == null ? null : (int[])a.Clone();
    }
}
