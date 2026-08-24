using AmazonianTrail.FreeSpins;
using AmazonianTrail.Round;

namespace AmazonianTrail.Stats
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

        public long[][] BaseWaysWins;
        public long[][] FreeWaysWins;

        // exact round-win value -> number of rounds with that win (drives Hits.csv)
        public Dictionary<long, long> Hits = new();
        public Dictionary<long, long> SpinCount100 = new();
        public Dictionary<long, long> SpinCount50 = new();
        public int playerBalance100 = 2000;
        public int playerBalance50 = 1000;
        public int spins100 = 0;
        public int spins50 = 0;

        public int[] freespinbuckets = new int[8];
        public int zerofg = 0;

        public static readonly double[] BucketEdgesXBet =
            { 0, 0.5, 1, 2, 5, 10, 20, 50, 100, 200, 500, 1000 };
        public long[] WinBuckets;

        public const int MaxCascadeBuckets = 16;

        public SimulationStats(int numSymbols, int NumReels)
        {
            _numSymbols = numSymbols;
            _clusterMaxSize = NumReels;

            CascadeDepth = new long[MaxCascadeBuckets];
            WinBuckets = new long[BucketEdgesXBet.Length + 1];

            BaseWaysWins = new long[numSymbols][];
            FreeWaysWins = new long[numSymbols][];
            for (int s = 0; s < numSymbols; s++)
            {
                BaseWaysWins[s] = new long[NumReels + 1];
                FreeWaysWins[s] = new long[NumReels + 1];
            }
        }

        public void RecordRound(RoundResult baseSpin, int roundWin, int featureWin, int bet, FreeSpinsResult? feature)
        {
            playerBalance100 += roundWin - bet;
            playerBalance50 += roundWin - bet;
            long k = 1;
            if (playerBalance100 < bet)
            {
                SpinCount100[spins100] = SpinCount100.TryGetValue(spins100, out k) ? k + 1 : 1;
                spins100 = 0;
                playerBalance100 = 100 * bet;
            }
            if (playerBalance50 < bet)
            {
                SpinCount50[spins50] = SpinCount50.TryGetValue(spins50, out k) ? k + 1 : 1;
                spins50 = 0;
                playerBalance50 = 50 * bet;
            }
            spins100++;
            spins50++;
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
            AddBaseWaysCounts(baseSpin.SymbolWaysPays);

            // feature
            if (feature != null)
            {
                FeatureTriggers++;
                if (featureWin == 0)
                    zerofg++;
                if (featureWin < 5 * bet)
                    freespinbuckets[0]++;
                if (featureWin >= 5 * bet && featureWin<10*bet)
                    freespinbuckets[1]++;
                if (featureWin >= 10 * bet && featureWin < 30 * bet)
                    freespinbuckets[2]++;
                if (featureWin >= 30 * bet && featureWin < 50 * bet)
                    freespinbuckets[3]++;
                if (featureWin >= 50 * bet && featureWin < 100 * bet)
                    freespinbuckets[4]++;
                if (featureWin >= 100 * bet && featureWin < 200 * bet)
                    freespinbuckets[5]++;
                if (featureWin >= 200 * bet && featureWin < 500 * bet)
                    freespinbuckets[6]++;
                if (featureWin >= 500 * bet)
                    freespinbuckets[7]++;
                TotalFreeSpinsAwarded += feature.FreeSpinsPlayed;
                TotalRetriggers += feature.RetriggerCount;
                AddFreeWaysCounts(feature.SymbolWaysPays);
            }
        }

        private void AddBaseWaysCounts(int[][]? src)
        {
            if (src == null) return;
            for (int s = 0; s < src.Length && s < _numSymbols; s++)
            {
                var row = src[s];
                if (row == null) continue;
                for (int size = 0; size < row.Length && size <= _clusterMaxSize; size++)
                    BaseWaysWins[s][size] += row[size];
            }
        }
        private void AddFreeWaysCounts(int[][]? src)
        {
            if (src == null) return;
            for (int s = 0; s < src.Length && s < _numSymbols; s++)
            {
                var row = src[s];
                if (row == null) continue;
                for (int size = 0; size < row.Length && size <= _clusterMaxSize; size++)
                    FreeWaysWins[s][size] += row[size];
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
            zerofg += other.zerofg;

            for (int i = 0; i < freespinbuckets.Length; i++)
                freespinbuckets[i] += other.freespinbuckets[i];

            if (other.MaxWin > MaxWin) MaxWin = other.MaxWin;

            for (int i = 0; i < CascadeDepth.Length; i++)
                CascadeDepth[i] += other.CascadeDepth[i];

            for (int i = 0; i < WinBuckets.Length; i++)
                WinBuckets[i] += other.WinBuckets[i];

            for (int s = 0; s < BaseWaysWins.Length; s++)
                for (int size = 0; size < BaseWaysWins[s].Length; size++)
                    BaseWaysWins[s][size] += other.BaseWaysWins[s][size];
            for (int s = 0; s < FreeWaysWins.Length; s++)
                for (int size = 0; size < FreeWaysWins[s].Length; size++)
                    FreeWaysWins[s][size] += other.FreeWaysWins[s][size];

            foreach (var kv in other.Hits)
                Hits[kv.Key] = Hits.TryGetValue(kv.Key, out long c) ? c + kv.Value : kv.Value;

            foreach (var kv in other.SpinCount100)
                SpinCount100[kv.Key] = SpinCount100.TryGetValue(kv.Key, out long c) ? c + kv.Value : kv.Value;

            foreach (var kv in other.SpinCount50)
                SpinCount50[kv.Key] = SpinCount50.TryGetValue(kv.Key, out long c) ? c + kv.Value : kv.Value;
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
