using AmazonianTrail.ConfigHandler;
using AmazonianTrail.Round;

namespace AmazonianTrail.WindowHandler
{
    public class ReelWindowGenerator
    {
        public void WindowGenerator(RoundResult result, RoundContext context, GameConfig config)
        {
            result.Stops = new int[config.NumReels];
            result.ReelWindow = new int[config.NumReels][];
            result.HorizontalStop = context.Rng.Next(result.HorizontalReel.Count);
            int nextstop = result.HorizontalStop;
            result.HorizontalReelDisplay = new int[config.NumReels - 2];
            if (result.multiplier == 1)
                result.multiplier = 0;
            for(int i=config.NumReels-3; i>=0; i--)
            {
                result.HorizontalReelDisplay[i] = result.HorizontalReel[nextstop];
                nextstop = (nextstop + 1) % result.HorizontalReel.Count;
                if (result.HorizontalReelDisplay[i] == config.FirstPayingSymbol)
                    result.multiplier += config.KittyMultiplier;
            }
            for (int i = 0; i < config.NumReels; i++)
            {
                result.ReelWindow[i] = new int[result.NumRows[i]];
                result.Stops[i] = context.Rng.Next(result.ReelStrips[i].Count);
                for (int j = 0; j < result.NumRows[i]; j++)
                {
                    result.ReelWindow[i][j] = result.ReelStrips[i][(result.Stops[i] + j) % result.ReelStrips[i].Count];
                    if (result.ReelWindow[i][j] == config.MysterySymbol)
                        result.ReelWindow[i][j] = result.MysteryReplacer;
                    if (result.ReelWindow[i][j]==config.WildSymbol && result.FrameWindow[i][j]==1)
                    {
                        while (result.ReelWindow[i][j] == config.WildSymbol)
                            result.ReelWindow[i][j] = result.ReelStrips[i][context.Rng.Next(result.ReelStrips[i].Count)];
                    }
                    if (result.ReelWindow[i][j] == config.ScatterSymbol)
                        result.FrameWindow[i][j] = 0;
                    if (result.ReelWindow[i][j] == config.FirstPayingSymbol)
                        result.multiplier+=config.KittyMultiplier;
                    
                }
            }
        }
    }
}
