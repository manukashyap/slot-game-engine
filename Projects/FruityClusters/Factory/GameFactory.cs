using SlotsHelper.Counters;
using FruityClusters.ConfigHandler;
using FruityClusters.Round;
using FruityClusters.ProfileHandler;
using FruityClusters.Rules;
using SlotsHelper.RNG;
using SlotsHelper.PayIdentification;
using FruityClusters.WindowHandler;
using FruityClusters.FreeSpins;

namespace FruityClusters.Factory
{
    public class GameFactory
    {
        private readonly GameConfig config;
        private readonly WindowSymbolCounter counter;
        public GameFactory(GameConfig _config, WindowSymbolCounter _counter)
        {
            config = _config;
            counter = _counter;
        }
        public PlaySingleRound CreateRoundEngine(int betVariant, BaseBetProfiles baseBet, AnteBetProfiles anteBet, Buy1_Profiles buy1, Buy2_Profiles buy2, RoundFrameObserver? observer=null)
        {
            var rng = new RngHelper();
            var context = new RoundContext(rng, counter, betVariant);
            var clusterEvaluator = new ClusterPays();
            var roundProfile = new RoundProfile(baseBet, anteBet, buy1, buy2);
            var profile = roundProfile.SelectProfile(betVariant);
            var rules = new BaseSpinRules(config, profile, clusterEvaluator);
            var collapser = new CascadeCollapser();
            var refill = new CascadeRefill();
            var cascadeEngine = new CascadeEngine(config, context, rules, collapser, refill, observer);
            var freeSpinRules = new FreeSpinRules(config, profile, clusterEvaluator);
            var freeSpinRunner=new FreeSpinsRunner(collapser, refill, config, freeSpinRules, observer);
            return new PlaySingleRound(config, context, cascadeEngine, freeSpinRunner, observer);

        }
    }
}
