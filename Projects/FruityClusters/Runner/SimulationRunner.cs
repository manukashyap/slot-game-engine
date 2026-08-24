using FruityClusters.ConfigHandler;
using FruityClusters.Factory;
using FruityClusters.ProfileHandler;
using FruityClusters.Stats;
using FruityClusters.Round;
using SlotsHelper.Counters;

namespace FruityClusters.Runner
{
    public class SimulationRunner
    {
        private readonly string _outputPath;

        public SimulationRunner(string outputPath)
        {
            _outputPath = outputPath;
        }
        public void Run(int threadCount, long iterations, int betVariant)
        {
            GameConfig config = new GameConfig();
            WindowSymbolCounter counter=new WindowSymbolCounter();
            GameFactory factory = new GameFactory(config, counter);
            var basebet = new BaseBetProfiles();
            var antebet = new AnteBetProfiles();
            var buy1=new Buy1_Profiles();
            var buy2 =new Buy2_Profiles();
            int overallBetMultiplier = 1;
            switch(betVariant)
            {
                case 0:
                    overallBetMultiplier = 1; 
                    break;
                case 1:
                    overallBetMultiplier = 3;
                    break;
                case 2:
                    overallBetMultiplier = 100;
                    break;
                case 3:
                    overallBetMultiplier = 500;
                    break;
                default:
                    overallBetMultiplier = 1;
                    break;
            }
            var GlobalStats = new SimulationStats(config.NumSymbols, config.ClusterMaxSize);
            object mergeLock=new object();

            long spinsPerThread = iterations / threadCount;
            long remainingSpins = iterations % threadCount;
            long completedSpins = 0;
            long progressStep = Math.Max(1, iterations / 10);
            string[] symbolNames = Enum.GetNames(typeof(GameConfig.Symbols));

            var startTime = DateTime.UtcNow;
            Parallel.For(0, threadCount, threadIndex =>
            {
                long spinsForThisThread = spinsPerThread
                    + (threadIndex == threadCount - 1 ? remainingSpins : 0);

                // each thread gets its own engine instances and its own RNG + stats
                var roundEngine = factory.CreateRoundEngine(betVariant, basebet, antebet, buy1, buy2);

                var localStats = new SimulationStats(config.NumSymbols, config.ClusterMaxSize);
                for (long i = 0; i < spinsForThisThread; i++)
                {
                    var request = new RoundRequest
                    {
                        Mode = RoundMode.Base,
                        Bet = config.TotalBet
                    };

                    var round = roundEngine.PlayRound(request);
                    int overallBet = overallBetMultiplier * config.TotalBet;
                    localStats.RecordRound(
                        round.Round,
                        round.TotalWin,
                        round.FeatureWin,
                        overallBet,
                        round.FreeSpins);

                    long completed = Interlocked.Increment(ref completedSpins);
                    if (completed % progressStep == 0)
                    {
                        double pct = (double)completed / iterations * 100;
                        Console.WriteLine($"Progress: {pct,5:F0}%  ({completed:N0}/{iterations:N0})");
                    }
                }

                lock (mergeLock)
                {
                    GlobalStats.Merge(localStats);
                }
            });

            var elapsed = DateTime.UtcNow - startTime;

            var writer = new PrintSimStats(_outputPath);
            writer.Write(GlobalStats, config.TotalBet * overallBetMultiplier, symbolNames);

            Console.WriteLine($"Spins: {iterations:N0}  Threads: {threadCount}  " + $"Time: {elapsed.TotalSeconds:F2}s  " + $"({iterations / Math.Max(1e-9, elapsed.TotalSeconds):N0} spins/s)");

        }
    }
}
