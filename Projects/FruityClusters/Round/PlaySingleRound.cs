using FruityClusters.ConfigHandler;
using FruityClusters.Frames;
using FruityClusters.FreeSpins;

namespace FruityClusters.Round
{
    public class PlaySingleRound
    {
        private readonly GameConfig config;
        private readonly RoundContext context;
        private readonly CascadeEngine cascadeEngine;
        private readonly FreeSpinsRunner freeSpinsRunner;
        private readonly RoundFrameObserver? observer;
        public PlaySingleRound(GameConfig _config, RoundContext _context, CascadeEngine _cascadeEngine, FreeSpinsRunner _freeSpinsRunner, RoundFrameObserver? _observer=null)
        {
            config = _config;
            context = _context;
            cascadeEngine = _cascadeEngine;
            freeSpinsRunner = _freeSpinsRunner;
            observer = _observer;
        }
        public RoundRecord PlayRound(RoundRequest request)
        {
            var round = (RoundResult)cascadeEngine.Round(request);
            int featureWin = 0;
            FreeSpinsResult?feature=null;
            if (round.FreeSpinsResult is FreeSpinsResult fsr)
            {
                round.FreeSpinsAwarded = fsr.SpinsAwarded;
                feature = freeSpinsRunner.Run(context, round.FreeSpinsAwarded, round.TotalWin);
                featureWin = feature.TotalWin;
                round.TotalWin += featureWin;
            }
            int basegamewin = round.TotalWin - featureWin;
            bool capped = config.WinCapActive && round.TotalWin >= config.WinThresholdMultiplier * config.TotalBet;
            if(capped)
            {
                round.TotalWin=config.WinThresholdMultiplier*config.TotalBet;
                if (basegamewin >= config.WinThresholdMultiplier * config.TotalBet)
                    featureWin = 0;
                else
                    featureWin = round.TotalWin - basegamewin;

            }
            return new RoundRecord
            {
                Round = round,
                FreeSpins = feature,
                FeatureWin = featureWin,
                TotalWin = round.TotalWin,
                Capped = capped,
                SymbolClusterWins=round.SymbolClusterPays,
                CascadeCount=round.CascadeCount
            };
        }
        public RoundRecord PlayRound(RoundRequest request, long playerBalance, int variantBetMultiplier, int playerBetMultiplier, out  FramesRecorder record, out long playerBalanceNew)
        {
            var result = PlayRound(request);
            playerBalanceNew = playerBalance - (config.TotalBet * variantBetMultiplier + result.TotalWin) * playerBetMultiplier;
            var frames = observer?.Frames;

            record = new FramesRecorder
            {
                Frames = frames.ToArray(),
            };
            return result;
        }
    }
}
