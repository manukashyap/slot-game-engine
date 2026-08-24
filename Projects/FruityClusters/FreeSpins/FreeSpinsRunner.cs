using FruityClusters.ConfigHandler;
using FruityClusters.Round;
using FruityClusters.Rules;
using FruityClusters.WindowHandler;

namespace FruityClusters.FreeSpins
{
    public class FreeSpinsRunner
    {
        private readonly CascadeCollapser collapser;
        private readonly CascadeRefill refill;
        private readonly GameConfig config;
        private readonly IRoundRules rules;
        private readonly RoundFrameObserver? observer;
        public FreeSpinsRunner(CascadeCollapser _collapser, CascadeRefill _refill, GameConfig _config, IRoundRules _rules, RoundFrameObserver? _observer=null)
        {
            collapser = _collapser;
            refill = _refill;
            config = _config;
            rules = _rules;
            observer = _observer;
        }
        public FreeSpinsResult Run(RoundContext context, int NumGamestoPlay, int baseWin)
        {
            var result=new FreeSpinsResult();
            var cascadeEngine = new CascadeEngine(config, context, rules, collapser, refill, observer);
            result.SymbolClusterPays = new int[config.NumSymbols][];
            for (int i = 0; i < config.NumSymbols; i++)
                result.SymbolClusterPays[i] = new int[config.ClusterMaxSize + 1];
            result.LockReelWindow = new int[config.NumReels][];
            for(int i=0; i< config.NumReels; i++)
            {
                result.LockReelWindow[i] = new int[config.NumRows[i]];
                for (int j = 0; j < config.NumRows[i]; j++)
                    if (context.betVariant == 3)
                        result.LockReelWindow[i][j] = 3;
            }
            bool cap = false;
            int debugval = 0;
            while(NumGamestoPlay>0)
            {
                NumGamestoPlay--;
                var RoundRequest = new RoundRequest
                {
                    Mode = RoundMode.FreeSpin,
                    Bet = config.TotalBet,
                };
                var round = (RoundResult)cascadeEngine.Round(RoundRequest, result.LockReelWindow, result.TotalWin, result.FreeSpinsPlayed, NumGamestoPlay);
                result.TotalWin += round.TotalWin;
                if (result.TotalWin + baseWin >= config.WinThresholdMultiplier * config.TotalBet)
                {
                    NumGamestoPlay = 0;
                    cap = true;

                }
                result.FreeSpinsPlayed++;
                for (int sym = 0; sym < round.SymbolClusterPays.Length; sym++)
                    for (int size = 0; size < round.SymbolClusterPays[sym].Length; size++)
                        result.SymbolClusterPays[sym][size] += round.SymbolClusterPays[sym][size];
                if(round.FreeSpinsResult!=null && cap==false)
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
