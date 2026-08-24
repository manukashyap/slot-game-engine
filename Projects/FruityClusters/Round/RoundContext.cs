using SlotsHelper.RNG;
using SlotsHelper.Counters;
using FruityClusters.ConfigHandler;

namespace FruityClusters.Round
{
    public class RoundContext
    {
        public RngHelper Rng { get; }
        public WindowSymbolCounter Counters { get; }
        public int betVariant { get; }
        public RoundContext(RngHelper rng, WindowSymbolCounter counters, int variant)
        {
            Rng = rng;
            Counters = counters;
            betVariant = variant;
        }
    }
}
