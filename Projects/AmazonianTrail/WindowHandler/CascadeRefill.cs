using AmazonianTrail.ConfigHandler;
using AmazonianTrail.Round;

namespace AmazonianTrail.WindowHandler
{
    public class CascadeRefill
    {
        public void RefillWindow(RoundResult result, GameConfig config, RoundContext context)
        {
            result.claw = false;
            int pointer = result.HorizontalStop;
            if (result.multiplier == 1)
                result.multiplier = 0;
            if (pointer < 0)
                pointer += result.HorizontalReel.Count;
            for(int i=config.NumReels-3; i>=0; i--)
            {
                    if (result.HorizontalReelDisplay[i] == -1)
                    {
                        result.HorizontalReelDisplay[i] = result.HorizontalReel[pointer];
                        if (result.HorizontalReelDisplay[i] == config.FirstPayingSymbol)
                            result.multiplier += config.KittyMultiplier;
                        pointer = (pointer + 1) % result.HorizontalReel.Count;
                    }
            }
            for(int i=0; i<config.NumReels; i++)
            {
                result.HorizontalStop = pointer;
                int stop = context.Rng.Next(result.ReelStrips[i].Count);
                for(int j=0; j < result.NumRows[i]; j++)
                {
                    if (result.ReelWindow[i][j] == -1)
                    {
                        result.ReelWindow[i][j] = result.ReelStrips[i][stop];
                        if (result.ReelWindow[i][j] == config.MysterySymbol)
                            result.ReelWindow[i][j] = result.MysteryReplacer;
                        if (result.ReelWindow[i][j] == config.FirstPayingSymbol)
                            result.multiplier += config.KittyMultiplier;
                        stop = (stop + 1) % result.ReelStrips[i].Count();
                    }
                    else
                    {
                        if (result.FrameWindow[i][j]==2 && result.WinReelWindow[i][j]==1)
                        {
                            int sym = result.ReelWindow[i][j];
                            while (result.ReelWindow[i][j] == sym)
                                result.ReelWindow[i][j] = 1 + context.Rng.Next(config.LastPayingSymbol - 1);
                            if (result.ReelWindow[i][j] == config.FirstPayingSymbol)
                                result.multiplier += config.KittyMultiplier;
                        }
                        if (result.FrameWindow[i][j]==3 && result.WinReelWindow[i][j]==1)
                        {
                            result.ReelWindow[i][j] = config.WildSymbol;
                            result.FrameWindow[i][j] = 0;
                        }
                    }
                }
            }
        }
    }
}
