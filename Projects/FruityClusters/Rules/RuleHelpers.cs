using FruityClusters.ConfigHandler;
using FruityClusters.Round;

namespace FruityClusters.Rules
{
    public class RuleHelpers
    {
        public void SetWinReelWindow(GameConfig config, RoundResult result, RoundContext context, List<int> ClusterIndices)
        {

            List<int> nonwildindices = new List<int>();
            nonwildindices.Clear();
            for (int q = 0; q < ClusterIndices.Count; q++)
            {
                if (result.ReelWindow[ClusterIndices[q] % config.NumReels][ClusterIndices[q] / config.NumReels] != config.WildSymbol)
                    nonwildindices.Add(ClusterIndices[q]);
                result.WinReelWindow[ClusterIndices[q] % config.NumReels][ClusterIndices[q] / config.NumReels] = 1;
            }
            long pick = context.Rng.NextLong(0, nonwildindices.Count);
            result.WinReelWindow[nonwildindices[(int)pick] % config.NumReels][nonwildindices[(int)pick] / config.NumReels] = 2;
        }
        public int SetMultiplier(GameConfig config, int[][] ReelWindow, int[][] LockReelWindow, int[] wildtrailcount, List<int> ClusterIndices, RoundMode Mode)
        {
            int multiplier = 0;
            if (Mode == RoundMode.FreeSpin)
            {
                for (int q = 0; q < ClusterIndices.Count(); q++)//keeps track of number of times a grid position is involved in a win
                {
                    if (ReelWindow[ClusterIndices[q] % config.NumReels][ClusterIndices[q] / config.NumReels] == config.WildSymbol)
                    {
                        wildtrailcount[ClusterIndices[q]]++;
                        if (wildtrailcount[ClusterIndices[q]] == 1)//prevents overcounting in case wild is involved in multiple winning clusters
                            LockReelWindow[ClusterIndices[q] % config.NumReels][ClusterIndices[q] / config.NumReels]++;
                    }
                    else
                        LockReelWindow[ClusterIndices[q] % config.NumReels][ClusterIndices[q] / config.NumReels]++;
                    if (LockReelWindow[ClusterIndices[q] % config.NumReels][ClusterIndices[q] / config.NumReels] >= 3 && LockReelWindow[ClusterIndices[q] % config.NumReels][ClusterIndices[q] / config.NumReels] < 9)
                        multiplier += (int)Math.Pow(2, LockReelWindow[ClusterIndices[q] % config.NumReels][ClusterIndices[q] / config.NumReels] - 2);
                    if (LockReelWindow[ClusterIndices[q] % config.NumReels][ClusterIndices[q] / config.NumReels] >= 9)
                        multiplier += config.MaxMultiplier;
                }
            }
            return multiplier;
        }
        public void MultiplierController(RoundResult result, RoundContext context, GameConfig config)
        {
            int multcontrolindex = context.Rng.GetIndex(config.MultiplierGrowthController);
            int lockreelthreshold = config.LockReelThreshold;
            if (context.betVariant > 1)
                lockreelthreshold = config.BuyBonusLockReelThreshold;
            if (multcontrolindex == 0)
            {
                for (int i = 0; i < config.NumReels - 1; i++)
                {
                    for (int j = 0; j < config.NumRows[i]; j++)
                    {
                        if (result.LockReelWindow[i][j] >= lockreelthreshold)
                        {
                            result.ReelWindow[i][j] = config.FirstPayingSymbol + context.Rng.GetIndex(result.MSWeights);
                            if (i > 0 && i < config.NumReels - 1 && j > 0 && j < config.NumRows[i] - 1)
                                while (result.ReelWindow[i - 1][j] == result.ReelWindow[i][j] || result.ReelWindow[i + 1][j] == result.ReelWindow[i][j] || result.ReelWindow[i][j - 1] == result.ReelWindow[i][j] || result.ReelWindow[i][j + 1] == result.ReelWindow[i][j])
                                    result.ReelWindow[i][j] = config.FirstPayingSymbol + context.Rng.GetIndex(result.MSWeights);
                            if (i == 0)
                            {
                                if (j == 0)
                                    while (result.ReelWindow[i + 1][j] == result.ReelWindow[i][j] || result.ReelWindow[i][j + 1] == result.ReelWindow[i][j])
                                        result.ReelWindow[i][j] = config.FirstPayingSymbol + context.Rng.GetIndex(result.MSWeights);
                                if (j > 0 && j < config.NumRows[i] - 1)
                                    while (result.ReelWindow[i + 1][j] == result.ReelWindow[i][j] || result.ReelWindow[i][j + 1] == result.ReelWindow[i][j] || result.ReelWindow[i][j - 1] == result.ReelWindow[i][j])
                                        result.ReelWindow[i][j] = config.FirstPayingSymbol + context.Rng.GetIndex(result.MSWeights);
                                if (j == config.NumRows[i] - 1)
                                    while (result.ReelWindow[i + 1][j] == result.ReelWindow[i][j] || result.ReelWindow[i][j - 1] == result.ReelWindow[i][j])
                                        result.ReelWindow[i][j] = config.FirstPayingSymbol + context.Rng.GetIndex(result.MSWeights);
                            }
                            if (i == config.NumReels - 1)
                            {
                                if (j == 0)
                                    while (result.ReelWindow[i - 1][j] == result.ReelWindow[i][j] || result.ReelWindow[i][j + 1] == result.ReelWindow[i][j])
                                        result.ReelWindow[i][j] = config.FirstPayingSymbol + context.Rng.GetIndex(result.MSWeights);
                                if (j > 0 && j < config.NumRows[i] - 1)
                                    while (result.ReelWindow[i - 1][j] == result.ReelWindow[i][j] || result.ReelWindow[i][j + 1] == result.ReelWindow[i][j] || result.ReelWindow[i][j - 1] == result.ReelWindow[i][j])
                                        result.ReelWindow[i][j] = config.FirstPayingSymbol + context.Rng.GetIndex(result.MSWeights);
                                if (j == config.NumRows[i] - 1)
                                    while (result.ReelWindow[i - 1][j] == result.ReelWindow[i][j] || result.ReelWindow[i][j - 1] == result.ReelWindow[i][j])
                                        result.ReelWindow[i][j] = config.FirstPayingSymbol + context.Rng.GetIndex(result.MSWeights);
                            }
                            if (j == 0)
                            {
                                if (i == 0)
                                    while (result.ReelWindow[i][j + 1] == result.ReelWindow[i][j] || result.ReelWindow[i + 1][j] == result.ReelWindow[i][j])
                                        result.ReelWindow[i][j] = config.FirstPayingSymbol + context.Rng.GetIndex(result.MSWeights);
                                if (i > 0 && i < config.NumReels - 1)
                                    while (result.ReelWindow[i + 1][j] == result.ReelWindow[i][j] || result.ReelWindow[i][j + 1] == result.ReelWindow[i][j] || result.ReelWindow[i - 1][j] == result.ReelWindow[i][j])
                                        result.ReelWindow[i][j] = config.FirstPayingSymbol + context.Rng.GetIndex(result.MSWeights);
                                if (i == config.NumReels - 1)
                                    while (result.ReelWindow[i - 1][j] == result.ReelWindow[i][j] || result.ReelWindow[i][j + 1] == result.ReelWindow[i][j])
                                        result.ReelWindow[i][j] = config.FirstPayingSymbol + context.Rng.GetIndex(result.MSWeights);
                            }
                            if (j == config.NumRows[i] - 1)
                            {
                                if (i == 0)
                                    while (result.ReelWindow[i + 1][j] == result.ReelWindow[i][j] || result.ReelWindow[i][j - 1] == result.ReelWindow[i][j])
                                        result.ReelWindow[i][j] = config.FirstPayingSymbol + context.Rng.GetIndex(result.MSWeights);
                                if (i > 0 && i < config.NumReels - 1)
                                    while (result.ReelWindow[i - 1][j] == result.ReelWindow[i][j] || result.ReelWindow[i][j - 1] == result.ReelWindow[i][j] || result.ReelWindow[i + 1][j] == result.ReelWindow[i][j])
                                        result.ReelWindow[i][j] = config.FirstPayingSymbol + context.Rng.GetIndex(result.MSWeights);
                                if (i == config.NumReels - 1)
                                    while (result.ReelWindow[i - 1][j] == result.ReelWindow[i][j] || result.ReelWindow[i][j - 1] == result.ReelWindow[i][j])
                                        result.ReelWindow[i][j] = config.FirstPayingSymbol + context.Rng.GetIndex(result.MSWeights);
                            }
                        }

                    }
                }
            }
        }
    }
}
