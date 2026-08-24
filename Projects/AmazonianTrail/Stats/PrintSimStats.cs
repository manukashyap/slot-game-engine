using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace AmazonianTrail.Stats
{
    public class PrintSimStats
    {
        private readonly string _outputPath;

        public PrintSimStats(string outputPath)
        {
            _outputPath = outputPath;
        }

        public void Write(SimulationStats stats, int bet, string[] symbolNames)
        {
            var sb = new StringBuilder();

            sb.AppendLine($"Rounds              : {stats.Rounds:N0}");
            sb.AppendLine($"Total bet           : {stats.TotalBet:N0}");
            sb.AppendLine($"Total win           : {stats.TotalWin:N0}");
            sb.AppendLine();
            sb.AppendLine($"RTP (total)         : {stats.Rtp * 100:F4} %");
            sb.AppendLine($"  base portion      : {stats.BaseRtp * 100:F4} %");
            sb.AppendLine($"  feature portion   : {stats.FeatureRtp * 100:F4} %");
            sb.AppendLine();
            sb.AppendLine($"Hit frequency       : {stats.HitFrequency * 100:F4} %");
            sb.AppendLine($"RTP std dev / round : {stats.RtpStdDev:F4}");
            sb.AppendLine($"Max win             : {stats.MaxWin:N0}  ({stats.MaxWinXBet(bet):F2} x bet)");
            sb.AppendLine();
            sb.AppendLine($"Trigger rate        : {stats.FeatureTriggerRate * 100:F4} %  "
                          + $"(1 in {(stats.FeatureTriggerRate > 0 ? 1.0 / stats.FeatureTriggerRate : 0):F0})");
            sb.AppendLine($"Triggers            : {stats.FeatureTriggers:N0}");
            sb.AppendLine($"Avg spins/trigger   : {stats.AvgFreeSpinsPerTrigger:F2}");
            sb.AppendLine($"Total retriggers    : {stats.TotalRetriggers:N0}");
            sb.AppendLine();


            sb.AppendLine("cascades per base round");
            for (int d = 0; d < stats.CascadeDepth.Length; d++)
            {
                long count = stats.CascadeDepth[d];
                if (count == 0) continue;
                double pct = stats.Rounds > 0 ? (double)count / stats.Rounds * 100 : 0;
                string label = d == SimulationStats.MaxCascadeBuckets - 1 ? $"{d}+" : d.ToString();
                sb.AppendLine($"  {label,-4} : {count,14:N0}  {pct,8:F4} %");
            }
            sb.AppendLine();

            string report = sb.ToString();
            Console.WriteLine(report);

            try
            {
                File.WriteAllText(_outputPath, report);
                Console.WriteLine($"(written to {_outputPath})");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"(could not write stats file: {ex.Message})");
            }
            WriteCsvReports(stats, bet, symbolNames);
        }
        public void WriteCsvReports(SimulationStats stats, int bet, string[] symbolNames)
        {
            string dir = Path.GetDirectoryName(_outputPath);
            if (string.IsNullOrEmpty(dir)) dir = ".";

            try
            {
                Directory.CreateDirectory(dir);
                WriteSessionStatsCsv(stats, bet, Path.Combine(dir, $"SessionStats.csv"));
                WriteBaseSymbolWaysWinsCsv(stats, symbolNames, Path.Combine(dir, $"BaseSymbolWaysWins.csv"));
                WriteFreeSymbolWaysWinsCsv(stats, symbolNames, Path.Combine(dir, $"FreeSpinsSymbolWaysWins.csv"));
                WriteHitsCsv(stats, bet, Path.Combine(dir, $"Hits.csv"));
                WriteSurvivalLogs100(stats, Path.Combine(dir, $"RoundCount100.csv"));
                WriteSurvivalLogs50(stats, Path.Combine(dir, $"RoundCount50.csv"));
                Console.WriteLine($"(CSVs written to {Path.GetFullPath(dir)})");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"(could not write CSV files: {ex.Message})");
            }
        }
        private static void WriteSessionStatsCsv(SimulationStats stats, int bet, string path)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Section,Metric,Value,SharePercent");

            void Row(string section, string metric, string value, string share = "")
                => sb.AppendLine($"{Csv(section)},{Csv(metric)},{value},{share}");

            Row("Summary", "Rounds", L(stats.Rounds));
            Row("Summary", "TotalBet", L(stats.TotalBet));
            Row("Summary", "TotalWin", L(stats.TotalWin));

            Row("RTP", "RTP_Total_pct", D(stats.Rtp * 100));
            Row("RTP", "RTP_Base_pct", D(stats.BaseRtp * 100));
            Row("RTP", "RTP_Feature_pct", D(stats.FeatureRtp * 100));

            Row("Summary", "HitFrequency_pct", D(stats.HitFrequency * 100));
            Row("Summary", "RtpStdDev_perRound", D(stats.RtpStdDev));
            Row("Summary", "MaxWin", L(stats.MaxWin));
            Row("Summary", "MaxWin_xBet", D(stats.MaxWinXBet(bet)));

            double rate = stats.FeatureTriggerRate;
            Row("FreeSpins", "TriggerRate_pct", D(rate * 100));
            Row("FreeSpins", "TriggerOneIn", D(rate > 0 ? 1.0 / rate : 0.0));
            Row("FreeSpins", "Triggers", L(stats.FeatureTriggers));
            Row("FreeSpins", "AvgSpinsPerTrigger", D(stats.AvgFreeSpinsPerTrigger));
            Row("FreeSpins", "TotalRetriggers", L(stats.TotalRetriggers));
            Row("FreeSpins", "ZeroFG", L(stats.zerofg));

            var edges = SimulationStats.BucketEdgesXBet;
            for (int i = 0; i < stats.WinBuckets.Length; i++)
            {
                string label =
                    i == 0 ? "0 (no win)" :
                    i < edges.Length ? $"[{edges[i - 1]:0.##}, {edges[i]:0.##})" :
                    $">= {edges[edges.Length - 1]:0.##}";
                long count = stats.WinBuckets[i];
                double pct = stats.Rounds > 0 ? (double)count / stats.Rounds * 100 : 0;
                Row("WinDistribution", label, L(count), D(pct));
            }

            for (int d = 0; d < stats.CascadeDepth.Length; d++)
            {
                long count = stats.CascadeDepth[d];
                if (count == 0) continue;
                double pct = stats.Rounds > 0 ? (double)count / stats.Rounds * 100 : 0;
                string label = d == SimulationStats.MaxCascadeBuckets - 1 ? $"{d}+" : d.ToString();
                Row("CascadeDepth", label, L(count), D(pct));
            }

            File.WriteAllText(path, sb.ToString());
        }

        private static void WriteBaseSymbolWaysWinsCsv(SimulationStats stats, string[] symbolNames, string path)
        {
            var sb = new StringBuilder();

            int maxSize = stats.BaseWaysWins.Length > 0 ? stats.BaseWaysWins[0].Length - 1 : 0;

            sb.Append("Symbol");
            for (int size = 0; size <= maxSize; size++)
                sb.Append(',').Append(size);
            sb.AppendLine();

            for (int s = 0; s < stats.BaseWaysWins.Length; s++)
            {
                string name = s < symbolNames.Length ? symbolNames[s] : s.ToString();
                sb.Append(Csv(name));
                for (int size = 0; size < stats.BaseWaysWins[s].Length; size++)
                    sb.Append(',').Append(L(stats.BaseWaysWins[s][size]));
                sb.AppendLine();
            }

            File.WriteAllText(path, sb.ToString());
        }
        private static void WriteFreeSymbolWaysWinsCsv(SimulationStats stats, string[] symbolNames, string path)
        {
            var sb = new StringBuilder();

            int maxSize = stats.FreeWaysWins.Length > 0 ? stats.FreeWaysWins[0].Length - 1 : 0;

            sb.Append("Symbol");
            for (int size = 0; size <= maxSize; size++)
                sb.Append(',').Append(size);
            sb.AppendLine();

            for (int s = 0; s < stats.FreeWaysWins.Length; s++)
            {
                string name = s < symbolNames.Length ? symbolNames[s] : s.ToString();
                sb.Append(Csv(name));
                for (int size = 0; size < stats.FreeWaysWins[s].Length; size++)
                    sb.Append(',').Append(L(stats.FreeWaysWins[s][size]));
                sb.AppendLine();
            }

            File.WriteAllText(path, sb.ToString());
        }
        private static void WriteHitsCsv(SimulationStats stats, int bet, string path)
        {
            var sb = new StringBuilder();
            sb.AppendLine("WinValue,Count,xBet,SharePercent");

            foreach (var kv in stats.Hits.OrderBy(k => k.Key))
            {
                double xBet = bet > 0 ? (double)kv.Key / bet : 0.0;
                double pct = stats.Rounds > 0 ? (double)kv.Value / stats.Rounds * 100 : 0.0;
                sb.AppendLine($"{L(kv.Key)},{L(kv.Value)},{D(xBet)},{D(pct)}");
            }

            File.WriteAllText(path, sb.ToString());
        }
        private static void WriteSurvivalLogs100(SimulationStats stats, string path)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Rounds Played,Count");

            foreach (var kv in stats.SpinCount100.OrderBy(k => k.Key))
            {
                sb.AppendLine($"{L(kv.Key)},{L(kv.Value)}");
            }

            File.WriteAllText(path, sb.ToString());
        }

        private static void WriteSurvivalLogs50(SimulationStats stats, string path)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Rounds Played,Count");

            foreach (var kv in stats.SpinCount50.OrderBy(k => k.Key))
            {
                sb.AppendLine($"{L(kv.Key)},{L(kv.Value)}");
            }

            File.WriteAllText(path, sb.ToString());
        }
        private static string L(long v) => v.ToString(CultureInfo.InvariantCulture);
        private static string D(double v) => v.ToString("0.######", CultureInfo.InvariantCulture);
        private static string Csv(string s)
            => (s.Contains(',') || s.Contains('"') || s.Contains('\n'))
                ? "\"" + s.Replace("\"", "\"\"") + "\""
                : s;
    }
}
