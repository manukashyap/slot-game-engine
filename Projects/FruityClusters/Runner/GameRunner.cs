using FruityClusters.ConfigHandler;
using FruityClusters.Factory;
using FruityClusters.Frames;
using FruityClusters.ProfileHandler;
using FruityClusters.Round;
using SlotsHelper.Counters;

namespace FruityClusters.Runner
{
    public class GameRunner
    {
        private readonly GameConfig config;
        private readonly WindowSymbolCounter counter;
        private readonly RoundFrameObserver observer;
        private readonly GameFactory factory;
        private readonly BaseBetProfiles baseBet;
        private readonly AnteBetProfiles anteBet;
        private readonly Buy1_Profiles buy1;
        private readonly Buy2_Profiles buy2;
        private readonly PlaySingleRound engine;
        private int variantBetMultiplier = 1;
        public GameRunner(int betVariant)
        {
            config = new GameConfig();
            counter= new WindowSymbolCounter();
            observer=new RoundFrameObserver();
            factory = new GameFactory(config, counter);
            baseBet = new BaseBetProfiles();
            anteBet = new AnteBetProfiles();
            buy1 = new Buy1_Profiles();
            buy2 = new Buy2_Profiles();
            engine = factory.CreateRoundEngine(betVariant, baseBet, anteBet, buy1, buy2, observer);
            switch (betVariant)
            {
                case 0:
                    variantBetMultiplier = 1;
                    break;
                case 1:
                    variantBetMultiplier = 3;
                    break;
                case 2:
                    variantBetMultiplier = 100;
                    break;
                case 3:
                    variantBetMultiplier = 500;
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
                new[]{1,2,3,4,5,6},
                new[]{2,3,4,5,6,1},
                new[]{1,2,3,4,5,6},
                new[]{2,3,4,5,6,1},
                new[]{1,2,3,4,5,6},
                new[]{2,3,4,5,6,1}
             };
            return grid;
        }
        public FramesRecorder PlayOneRound(long playerBalance, int playerBetMultiplier, out long playerBalanceNew)
        {
            var _observer = observer;
            _observer.Reset();
            engine.PlayRound(
                new RoundRequest { Mode = RoundMode.Base, Bet = config.TotalBet }, playerBalance, variantBetMultiplier, playerBetMultiplier,
                out var record, out playerBalanceNew);
            return record;
        }
    }
}
