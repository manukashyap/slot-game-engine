using SlotsHelper.Counters;
using SlotsHelper.RNG;

namespace AmazonianTrail.Round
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
