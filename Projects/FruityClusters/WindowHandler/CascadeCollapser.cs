using FruityClusters.ConfigHandler;
using FruityClusters.Round;

namespace FruityClusters.WindowHandler
{
    public class CascadeCollapser
    {
        public void Collapse(RoundResult result, GameConfig config)
        {
            int[][] collapsedWindow = new int[config.NumReels][];
            for (int i = 0; i < config.NumReels; i++)
            {
                collapsedWindow[i] = new int[config.NumRows[i]];
                for (int j = 0; j < config.NumRows[i]; j++)
                    collapsedWindow[i][j] = -1;
            }

            for (int reel = 0; reel < config.NumReels; reel++)
            {
                int rowCounter = config.NumRows[reel] - 1;
                for (int row = config.NumRows[reel] - 1; row >= 0; row--)
                {
                    if (result.WinReelWindow[reel][row] != 1)
                    {
                        if (result.WinReelWindow[reel][row] == 2)
                            collapsedWindow[reel][rowCounter] = config.WildSymbol;
                        else
                            collapsedWindow[reel][rowCounter] = result.ReelWindow[reel][row];
                        rowCounter--;
                    }
                }
            }
            result.ReelWindow = collapsedWindow;
            for (int i = 0; i < config.NumReels; i++)
                for (int j = 0; j < config.NumRows[i]; j++)
                    if (result.ReelWindow[i][j] == -1)
                        result.Stops[i]--;
        }
    }
}
