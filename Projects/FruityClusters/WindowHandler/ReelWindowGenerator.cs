using FruityClusters.ConfigHandler;
using FruityClusters.Round;

namespace FruityClusters.WindowHandler
{
    public class ReelWindowGenerator
    {
        public void WindowGenerator(RoundResult result, RoundContext context, GameConfig config)
        {
            result.Stops = new int[config.NumReels];
            result.ReelWindow = new int[config.NumReels][];
            for(int i=0; i<config.NumReels; i++)
            {
                result.ReelWindow[i] = new int[config.NumRows[i]];
                result.Stops[i] = context.Rng.Next(result.ReelStrips[i].Count);
                for (int j = 0; j < config.NumRows[i]; j++)
                {
                    result.ReelWindow[i][j] = result.ReelStrips[i][(result.Stops[i] + j) % result.ReelStrips[i].Count];
                    if (result.ReelWindow[i][j] == config.MysterySymbol)
                        result.ReelWindow[i][j] = result.MysteryReplacer;
                }
            }
        }
    }
    
}
