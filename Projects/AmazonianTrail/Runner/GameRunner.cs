using AmazonianTrail.ConfigHandler;
using AmazonianTrail.Factory;
using AmazonianTrail.Frames;
using AmazonianTrail.ProfileHandler;
using AmazonianTrail.Round;
using SlotsHelper.Counters;

namespace AmazonianTrail.Runner
{
    public class GameRunner
    {
        private readonly GameConfig config;
        private readonly WindowSymbolCounter counter;
        private readonly RoundFrameObserver observer;
        private readonly GameFactory factory;
        private readonly BaseBetProfiles baseBet;
        private readonly AnteBetProfiles anteBet;
        private readonly BuyProfiles buy;
        private readonly PlaySingleRound engine;
        private int variantBetMultiplier = 1;
        public GameRunner(int betVariant)
        {
            config = new GameConfig();
            counter = new WindowSymbolCounter();
            observer = new RoundFrameObserver();
            factory = new GameFactory(config, counter);
            baseBet = new BaseBetProfiles();
            anteBet = new AnteBetProfiles();
            buy = new BuyProfiles();
            engine = factory.CreateRoundEngine(betVariant, baseBet, anteBet, buy, observer);
            switch (betVariant)
            {
                case 0:
                    variantBetMultiplier = 1;
                    break;
                case 1:
                    variantBetMultiplier = 3;
                    break;
                case 2:
                    variantBetMultiplier = 80;
                    break;
                default:
                    variantBetMultiplier = 1;
                    break;
            }

        }
        public int[][] DisplayInitGrid()
        {
            int[][] grid = new int[][]
             {
                new[]{1,2,3,1,2,3},
                new[]{4,5,6,4,5,6},
                new[]{1,2,3,4,5,6},
                new[]{2,3,4,5,6,1},
                new[]{1,2,3,4,5,6},
                new[]{2,3,4,5,6,1}
             };
            return grid;
        }
        public int[] DisplayHorizontalGrid()
        {
            int[] grid = { 7, 8, 9, 10, 11 };
            return grid;
        }
        public FramesRecorder PlayOneRound(double playerBalance,  out double playerBalanceNew)
        {
            var _observer = observer;
            _observer.Reset();
            engine.PlayRound(
                new RoundRequest { Mode = RoundMode.Base, Bet = config.TotalBet }, playerBalance, variantBetMultiplier,
                out var record, out playerBalanceNew);
            return record;
        }
    }
}
