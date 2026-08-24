using FruityClusters.FreeSpins;
using FruityClusters.Round;
using System.Collections.Generic;
using System.Text;

namespace FruityClusters.Stats
{
    public class SimulationStats
    {
        private readonly int _numSymbols;
        private readonly int _clusterMaxSize;

        public long Rounds;
        public long TotalBet;
        public long TotalWin;
        public long TotalBaseWin;
        public long TotalFeatureWin;

        public long HitRounds;

        public double SumRtp;
        public double SumRtpSq;

        public long MaxWin;

        // --- feature counters ---
        public long FeatureTriggers;
        public long TotalFreeSpinsAwarded;
        public long TotalRetriggers;

        public long[] CascadeDepth;

        public long[][] BaseClusterSizeCounts;
        public long[][] FreeClusterSizeCounts;

        // exact round-win value -> number of rounds with that win (drives Hits.csv)
        public Dictionary<long, long> Hits = new();

        public static readonly double[] BucketEdgesXBet =
            { 0, 0.5, 1, 2, 5, 10, 20, 50, 100, 200, 500, 1000 };
        public long[] WinBuckets;

        public const int MaxCascadeBuckets = 16;

        public SimulationStats(int numSymbols, int clusterMaxSize)
        {
            _numSymbols = numSymbols;
            _clusterMaxSize = clusterMaxSize;

            CascadeDepth = new long[MaxCascadeBuckets];
            WinBuckets = new long[BucketEdgesXBet.Length + 1];

            BaseClusterSizeCounts = new long[numSymbols][];
            FreeClusterSizeCounts = new long[numSymbols][];
            for (int s = 0; s < numSymbols; s++)
            {
                BaseClusterSizeCounts[s] = new long[clusterMaxSize + 1];
                FreeClusterSizeCounts[s] = new long[clusterMaxSize + 1];
            }
        }

        public void RecordRound(RoundResult baseSpin, int roundWin, int featureWin, int bet, FreeSpinsResult? feature)
        {
            Rounds++;
            TotalBet += bet;
            TotalWin += roundWin;
            TotalFeatureWin += featureWin;
            TotalBaseWin += (roundWin - featureWin);
            if (roundWin > 0)
                HitRounds++;

            double rtp = bet > 0 ? (double)roundWin / bet : 0.0;
            SumRtp += rtp;
            SumRtpSq += rtp * rtp;

            if (roundWin > MaxWin)
                MaxWin = roundWin;

            // exact-win-value tally
            Hits[roundWin] = Hits.TryGetValue(roundWin, out long c) ? c + 1 : 1;

            // cascade depth (base spin)
            int depth = baseSpin.CascadeCount;
            if (depth >= MaxCascadeBuckets) depth = MaxCascadeBuckets - 1;
            if (depth < 0) depth = 0;
            CascadeDepth[depth]++;

            // win-size bucket
            WinBuckets[BucketIndex(rtp)]++;

            // base-spin cluster histogram
            AddBaseClusterCounts(baseSpin.SymbolClusterPays);

            // feature
            if (feature != null)
            {
                FeatureTriggers++;
                TotalFreeSpinsAwarded += feature.FreeSpinsPlayed;
                TotalRetriggers += feature.RetriggerCount;
                AddFreeClusterCounts(feature.SymbolClusterPays);
            }
        }

        private void AddBaseClusterCounts(int[][]? src)
        {
            if (src == null) return;
            for (int s = 0; s < src.Length && s < _numSymbols; s++)
            {
                var row = src[s];
                if (row == null) continue;
                for (int size = 0; size < row.Length && size <= _clusterMaxSize; size++)
                    BaseClusterSizeCounts[s][size] += row[size];
            }
        }
        private void AddFreeClusterCounts(int[][]? src)
        {
            if (src == null) return;
            for (int s = 0; s < src.Length && s < _numSymbols; s++)
            {
                var row = src[s];
                if (row == null) continue;
                for (int size = 0; size < row.Length && size <= _clusterMaxSize; size++)
                    FreeClusterSizeCounts[s][size] += row[size];
            }
        }
        private static int BucketIndex(double rtp)
        {
            if (rtp <= 0) return 0;
            for (int i = 1; i < BucketEdgesXBet.Length; i++)
                if (rtp < BucketEdgesXBet[i])
                    return i;
            return BucketEdgesXBet.Length; // tail
        }

        public void Merge(SimulationStats other)
        {
            Rounds += other.Rounds;
            TotalBet += other.TotalBet;
            TotalWin += other.TotalWin;
            TotalBaseWin += other.TotalBaseWin;
            TotalFeatureWin += other.TotalFeatureWin;
            HitRounds += other.HitRounds;
            SumRtp += other.SumRtp;
            SumRtpSq += other.SumRtpSq;
            TotalFreeSpinsAwarded += other.TotalFreeSpinsAwarded;
            TotalRetriggers += other.TotalRetriggers;
            FeatureTriggers += other.FeatureTriggers;

            if (other.MaxWin > MaxWin) MaxWin = other.MaxWin;

            for (int i = 0; i < CascadeDepth.Length; i++)
                CascadeDepth[i] += other.CascadeDepth[i];

            for (int i = 0; i < WinBuckets.Length; i++)
                WinBuckets[i] += other.WinBuckets[i];

            for (int s = 0; s < BaseClusterSizeCounts.Length; s++)
                for (int size = 0; size < BaseClusterSizeCounts[s].Length; size++)
                    BaseClusterSizeCounts[s][size] += other.BaseClusterSizeCounts[s][size];
            for (int s = 0; s < FreeClusterSizeCounts.Length; s++)
                for (int size = 0; size < BaseClusterSizeCounts[s].Length; size++)
                    FreeClusterSizeCounts[s][size] += other.FreeClusterSizeCounts[s][size];

            foreach (var kv in other.Hits)
                Hits[kv.Key] = Hits.TryGetValue(kv.Key, out long c) ? c + kv.Value : kv.Value;
        }

        public double Rtp => TotalBet > 0 ? (double)TotalWin / TotalBet : 0.0;
        public double BaseRtp => TotalBet > 0 ? (double)TotalBaseWin / TotalBet : 0.0;
        public double FeatureRtp => TotalBet > 0 ? (double)TotalFeatureWin / TotalBet : 0.0;
        public double HitFrequency => Rounds > 0 ? (double)HitRounds / Rounds : 0.0;

        public double RtpVariance
        {
            get
            {
                if (Rounds == 0) return 0.0;
                double mean = SumRtp / Rounds;
                return (SumRtpSq / Rounds) - (mean * mean);
            }
        }
        public double RtpStdDev => Math.Sqrt(Math.Max(0.0, RtpVariance));

        public double MaxWinXBet(int bet) => bet > 0 ? (double)MaxWin / bet : 0.0;

        public double FeatureTriggerRate => Rounds > 0 ? (double)FeatureTriggers / Rounds : 0.0;
        public double AvgFreeSpinsPerTrigger =>
            FeatureTriggers > 0 ? (double)TotalFreeSpinsAwarded / FeatureTriggers : 0.0;
    }
}
