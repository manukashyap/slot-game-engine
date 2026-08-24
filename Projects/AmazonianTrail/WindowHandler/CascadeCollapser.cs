using AmazonianTrail.ConfigHandler;
using AmazonianTrail.Round;

namespace AmazonianTrail.WindowHandler
{
    public class CascadeCollapser
    {
        public void Collapse(RoundResult result, GameConfig config, RoundContext context)
        {
            int[] horizontalCollapser = new int[config.NumReels - 2];
            int horizontalcounter = 0;
            int[] newaddedwinrows=new int[config.NumReels];
            int[] newaddedloserows = new int[config.NumReels];
            int[] winrows=new int[config.NumReels];
            int[] loserows = new int[config.NumReels];
            List<int>[] CollapsedReels = new List<int>[config.NumReels];
            List<int>[] NewFrameWindow = new List<int>[config.NumReels];
            List<int>[] NewSymbolSize = new List<int>[config.NumReels];
            List<int>[] NewWinReelWindow = new List<int>[config.NumReels];
            for (int i = 0; i < config.NumReels; i++)
            {
                NewWinReelWindow[i] = new List<int>();
                if (i > 0 && i < config.NumReels - 1)
                    horizontalCollapser[i - 1] = -1;
            }
            bool Claw = false;
            int[] kittyClawWeights = new int[2];
            if(result.Mode==RoundMode.Base)
                Array.Copy(config.KittyClawWeights_BG,kittyClawWeights, config.KittyClawWeights_BG.Length);
            if (result.Mode == RoundMode.FreeSpin)
                Array.Copy(config.KittyClawWeights_FG, kittyClawWeights, config.KittyClawWeights_FG.Length);
            if (context.Rng.GetIndex(kittyClawWeights) == 1)
            {
                Claw = true;
                result.claw = true;
            }
            for(int i=0; i<=config.NumReels-3; i++)
            {

                    if (result.HorizontalWinCells[i] == 0)
                    {
                        horizontalCollapser[horizontalcounter] = result.HorizontalReelDisplay[i];
                        horizontalcounter++;
                    }
                    else
                        result.HorizontalStop--;
            }
            for (int reel = 0; reel < config.NumReels; reel++)
            {
                CollapsedReels[reel] = new List<int>();
                NewFrameWindow[reel] = new List<int>();
                NewSymbolSize[reel] = new List<int>();
                for (int row = 0; row < result.NumRows[reel]; row++)
                {
                    if (result.WinReelWindow[reel][row] != 0 && result.FrameWindow[reel][row]==0)
                        winrows[reel] += result.SymbolSizeWindow[reel][row];
                    else
                    {
                        if (Claw == true)
                        {
                            if (result.FrameWindow[reel][row] == 0)
                            {
                                for (int j = 0; j < result.SymbolSizeWindow[reel][row]; j++)
                                {
                                    CollapsedReels[reel].Add(result.ReelWindow[reel][row]);
                                    if (result.ReelWindow[reel][row] == config.FirstPayingSymbol && j < result.SymbolSizeWindow[reel][row]-1)
                                        result.multiplier += config.KittyMultiplier;
                                    NewWinReelWindow[reel].Add(result.WinReelWindow[reel][row]);
                                    NewFrameWindow[reel].Add(0);
                                    NewSymbolSize[reel].Add(1);
                                    loserows[reel]++;
                                }
                            }
                            else
                            {
                                CollapsedReels[reel].Add(result.ReelWindow[reel][row]);
                                NewFrameWindow[reel].Add(result.FrameWindow[reel][row]);
                                NewWinReelWindow[reel].Add(result.WinReelWindow[reel][row]);
                                NewSymbolSize[reel].Add(result.SymbolSizeWindow[reel][row]);
                                loserows[reel]++;
                            }
                        }
                        else
                        {
                            CollapsedReels[reel].Add(result.ReelWindow[reel][row]);
                            NewFrameWindow[reel].Add(result.FrameWindow[reel][row]);
                            NewWinReelWindow[reel].Add(result.WinReelWindow[reel][row]);
                            NewSymbolSize[reel].Add(result.SymbolSizeWindow[reel][row]);
                            loserows[reel]++;
                        }
                    }
                }
            }
            Array.Copy(horizontalCollapser, result.HorizontalReelDisplay, horizontalCollapser.Length);
            for (int i = 0; i < config.NumReels; i++)
            {
                result.NumRows[i] = winrows[i] + loserows[i];
                result.ReelWindow[i] = new int[result.NumRows[i]];
                result.FrameWindow[i] = new int[result.NumRows[i]];
                result.SymbolSizeWindow[i] = new int[result.NumRows[i]];
                result.WinReelWindow[i]=new int[result.NumRows[i]];
                for (int j = 0; j < result.NumRows[i]; j++)
                {
                    if (j < winrows[i])
                    {
                        result.ReelWindow[i][j] = -1;
                        result.FrameWindow[i][j] = 0;
                        result.SymbolSizeWindow[i][j] = 1;
                        result.WinReelWindow[i][j] = 0;
                    }
                    else
                    {
                        result.ReelWindow[i][j] = CollapsedReels[i][j - winrows[i]];
                        result.FrameWindow[i][j] = NewFrameWindow[i][j - winrows[i]];
                        result.SymbolSizeWindow[i][j] = NewSymbolSize[i][j - winrows[i]];
                        result.WinReelWindow[i][j] = NewWinReelWindow[i][j - winrows[i]];
                    }
                }
            }
        }
    }
}
