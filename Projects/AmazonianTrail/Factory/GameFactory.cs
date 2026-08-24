using AmazonianTrail.ConfigHandler;
using AmazonianTrail.FreeSpins;
using AmazonianTrail.ProfileHandler;
using AmazonianTrail.Round;
using AmazonianTrail.Rules;
using AmazonianTrail.WindowHandler;
using SlotsHelper.Counters;
using SlotsHelper.PayIdentification;
using SlotsHelper.RNG;
using System;
using System.Collections.Generic;
using System.Text;

namespace AmazonianTrail.Factory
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
        public PlaySingleRound CreateRoundEngine(int betVariant, BaseBetProfiles baseBet, AnteBetProfiles anteBet, BuyProfiles buy, RoundFrameObserver? observer = null)
        {
            var rng = new RngHelper();
            var context = new RoundContext(rng, counter, betVariant);
            var waysEvaluator = new WaysPays();
            var roundProfile = new RoundProfile(baseBet, anteBet, buy);
            var profile = roundProfile.SelectProfile(betVariant);
            var rules = new BaseSpinRules(config, profile, waysEvaluator);
            var collapser = new CascadeCollapser();
            var refill = new CascadeRefill();
            var cascadeEngine = new CascadeEngine(config, context, rules, collapser, refill, observer);
            var freeSpinRules = new FreeSpinRules(config, profile, waysEvaluator);
            var freeSpinRunner = new FreeSpinsRunner(collapser, refill, config, freeSpinRules, observer);
            return new PlaySingleRound(config, context, cascadeEngine, freeSpinRunner, observer);

        }
    }
}
