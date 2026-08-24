using FruityClusters.ConfigHandler;
using FruityClusters.Round;

namespace FruityClusters.WindowHandler
{
    public class CascadeRefill
    {
        public void RefillWindow(RoundResult result,  GameConfig config)
        {
            for(int i=0; i<config.NumReels; i++)
            {
                int pointer = result.Stops[i];
                for(int j=0; j < config.NumRows[i]; j++)
                {
                    if (result.ReelWindow[i][j]==-1)
                    {
                        if (pointer < 0)
                            pointer += result.ReelStrips[i].Count();
                        result.ReelWindow[i][j] = result.ReelStrips[i][pointer];
                        if (result.ReelWindow[i][j] == config.MysterySymbol)
                            result.ReelWindow[i][j] = result.MysteryReplacer;
                        pointer = (pointer + 1) % result.ReelStrips[i].Count();
                    }
                }
            }
        }
    }
}
