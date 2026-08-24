using AmazonianTrail.ConfigHandler;
using AmazonianTrail.Round;
using AmazonianTrail.Rules;
using AmazonianTrail.WindowHandler;
using System;
using System.Collections.Generic;
using System.Text;

namespace AmazonianTrail.FreeSpins
{
    public class FreeSpinsRunner
    {
        private readonly CascadeCollapser collapser;
        private readonly CascadeRefill refill;
        private readonly GameConfig config;
        private readonly IRoundRules rules;
        private readonly RoundFrameObserver? observer;
        public FreeSpinsRunner(CascadeCollapser _collapser, CascadeRefill _refill, GameConfig _config, IRoundRules _rules, RoundFrameObserver? _observer = null)
        {
            collapser = _collapser;
            refill = _refill;
            config = _config;
            rules = _rules;
            observer = _observer;
        }
        public FreeSpinsResult Run(RoundContext context, int NumGamestoPlay, int baseWin)
        {
            var result = new FreeSpinsResult();
            var cascadeEngine = new CascadeEngine(config, context, rules, collapser, refill, observer);
            result.SymbolWaysPays = new int[config.NumSymbols][];
            for (int i = 0; i < config.NumSymbols; i++)
                result.SymbolWaysPays[i] = new int[config.NumReels + 1];
            bool cap = false;
            result.multiplier = 2;
            while (NumGamestoPlay > 0)
            {
                NumGamestoPlay--;
                var RoundRequest = new RoundRequest
                {
                    Mode = RoundMode.FreeSpin,
                    Bet = config.TotalBet,
                };
                var round = (RoundResult)cascadeEngine.Round(RoundRequest, result.multiplier, result.TotalWin, result.FreeSpinsPlayed, NumGamestoPlay);
                result.TotalWin += round.TotalWin;
                result.multiplier=round.multiplier;
                if (result.TotalWin + baseWin >= config.WinThresholdMultiplier * config.TotalBet)
                {
                    NumGamestoPlay = 0;
                    cap = true;

                }
                result.FreeSpinsPlayed++;
                for (int sym = 0; sym < round.SymbolWaysPays.Length; sym++)
                    for (int size = 0; size < round.SymbolWaysPays[sym].Length; size++)
                        result.SymbolWaysPays[sym][size] += round.SymbolWaysPays[sym][size];
                if (round.FreeSpinsResult != null && cap == false)
                {
                    var retrigger = (FreeSpinsResult)round.FreeSpinsResult;
                    if (retrigger.isRetrigger)
                    {
                        NumGamestoPlay += retrigger.SpinsAdded;
                        result.RetriggerCount++;
                    }
                }
            }
            return result;
        }
    }
}
