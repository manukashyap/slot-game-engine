namespace FruityClusters
{
    internal class Program
    {
        static void Main(string[] args)
        {

            long iterations = args.Length > 0 && long.TryParse(args[0], out var it) ? it : 100_000_000;
            int threads = args.Length > 1 && int.TryParse(args[1], out var th) ? th : Environment.ProcessorCount;
            //threads = 1;
            int betVariant = 0;
            string outputPath = args.Length > 2 ? args[2] : "sim_stats.txt";

            Console.WriteLine($"Running {iterations:N0} spins on {threads} threads...");

            var runner = new FruityClusters.Runner.SimulationRunner(outputPath);
            runner.Run(threads, iterations, betVariant);

            //var runner = new FruityClusters.Runner.GameRunner(betVariant);
            //var record = runner.PlayOneRound();

            //string json = System.Text.Json.JsonSerializer.Serialize(record,
            //    new System.Text.Json.JsonSerializerOptions { WriteIndented = true });

            //System.IO.File.WriteAllText("round.json", json);
            //Console.WriteLine(System.IO.Path.GetFullPath("round.json"));
            //Console.WriteLine(json);
        }
    }
}
