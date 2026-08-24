using FruityClusters.ConfigHandler;
using FruityClusters.ProfileHandler;
using FruityClusters.Round;
using FruityClusters.WindowHandler;
using SlotsHelper.Counters;
using SlotsHelper.PayIdentification;
using FruityClusters.FreeSpins;

namespace FruityClusters.Rules
{
    public class BaseSpinRules : IRoundRules
    {
        private readonly GameConfig config;
        private readonly IGameProfile profile;
        private readonly ClusterPays clusterEvaluator;
        private readonly RoundFrameObserver? observer;
        public BaseSpinRules(GameConfig _config, IGameProfile _profile, ClusterPays _clusterEvaluator, RoundFrameObserver? _observer=null)
        {
            config = _config;
            profile = _profile;
            clusterEvaluator = _clusterEvaluator;
            observer = _observer;
        }
        ReelWindowGenerator generator = new ReelWindowGenerator();
        RuleHelpers helper = new RuleHelpers();
        WindowSymbolCounter counter = new WindowSymbolCounter();

        public RoundResult CreateResult(RoundRequest request)
        {
            return new RoundResult
            {
                Bet = request.Bet,
                Mode = request.Mode,
            };
        }
        public void GenerateWindow(RoundResult result, RoundContext context)
        {
            result.WinReelWindow = new int[config.NumReels][];
            result.VisitCount = new int[config.NumReels][];
            result.SymbolWinValues = new int[config.NumReels][];
            for (int i = 0; i < config.NumReels; i++)
            {
                result.WinReelWindow[i] = new int[config.NumRows[i]];
                result.VisitCount[i] = new int[config.NumRows[i]];
                result.SymbolWinValues[i] = new int[config.NumRows[i]];
            }
            int profileindex = context.Rng.GetIndex(profile.BG_Profile_Weights);
            List<int>[] ReelStrips = new List<int>[config.NumReels];
            int[] BG_Mystery_Weights = new int[config.LastPayingSymbol];
            if (profileindex == 0)
            {
                result.ReelStrips = profile.ReelStrips_BG1;
                Array.Copy(profile.MysteryWeights_BG1, BG_Mystery_Weights, profile.MysteryWeights_BG1.Length);
            }
            if (profileindex == 1)
            {
                result.ReelStrips = profile.ReelStrips_BG2;
                Array.Copy(profile.MysteryWeights_BG2, BG_Mystery_Weights, profile.MysteryWeights_BG2.Length);
            }
            if (profileindex == 2)
            {
                result.ReelStrips = profile.ReelStrips_BG3;
                Array.Copy(profile.MysteryWeights_BG3, BG_Mystery_Weights, profile.MysteryWeights_BG3.Length);
            }
            result.MysteryReplacer = config.FirstPayingSymbol + context.Rng.GetIndex(BG_Mystery_Weights);
            generator.WindowGenerator(result, context, config);
            result.LockReelWindow = new int[config.NumReels][];
            for (int i = 0; i < config.NumReels; i++)
                result.LockReelWindow[i] = new int[config.NumRows[i]];
            result.SymbolClusterPays = new int[config.NumSymbols][];
            for (int i = 0; i < config.NumSymbols; i++)
                result.SymbolClusterPays[i] = new int[config.ClusterMaxSize + 1];

        }
        public void EvaluatePays(RoundResult result, RoundContext context)
        {
            for (int sym = config.FirstPayingSymbol; sym <= config.LastPayingSymbol; sym++)
            {
                for (int i = 0; i < config.NumReels; i++)
                    for (int j = 0; j < config.NumRows[i]; j++)
                        if (result.ReelWindow[i][j] == config.WildSymbol)
                            result.VisitCount[i][j] = 0;

                for (int i = 0; i < config.NumReels; i++)
                {
                    for (int j = 0; j < config.NumRows[i]; j++)
                    {
                        if (result.ReelWindow[i][j] == sym && result.VisitCount[i][j] == 0)
                        {
                            result.Clusters = clusterEvaluator.ClusterFind(sym, config.WildSymbol, result.ReelWindow, result.VisitCount, i, j, config.NumReels, config.NumRows[0], config.ClusterMaxSize);
                            if (result.Clusters.clusterlength >= config.ClusterMinSize)
                            {
                                result.CascadeContinue = true;
                                helper.SetWinReelWindow(config, result, context, result.Clusters.clusterindices);
                                result.ClusterPayAmount += config.SymbolPays[sym - 1, result.Clusters.clusterlength];
                                result.SymbolWinValues[i][j]= config.SymbolPays[sym - 1, result.Clusters.clusterlength]; ;
                                result.TotalWin += config.SymbolPays[sym - 1, result.Clusters.clusterlength];
                                result.SymbolClusterPays[sym][result.Clusters.clusterlength]++;
                            }
                        }
                    }
                }
            }
        }

        public void ResetForCascade(RoundResult result)
        {
            for (int i = 0; i < config.NumReels; i++)
            {
                for (int j = 0; j < config.NumRows[i]; j++)
                {
                    result.WinReelWindow[i][j] = 0;
                    result.VisitCount[i][j] = 0;
                }
            }
        }
        public void CheckTriggers(RoundResult result, RoundContext context)
        {
            int scattercount = counter.pictureCount(result.ReelWindow, config.NumReels, config.NumRows, config.ScatterSymbol);
            if (scattercount >= config.ScatterTriggerThreshold)
            {
                int spinsAwarded = config.BaseFreeSpinsAwarded + (scattercount - config.ScatterTriggerThreshold) * config.ExtraSpinsPerScatterAboveThreshold;
                result.FreeSpinsResult = new FreeSpinsResult
                {
                    SpinsAwarded = spinsAwarded,
                    isFreeSpin=true
                };
            }
        }
    }
}
