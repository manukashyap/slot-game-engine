namespace AmazonianTrail
{
    internal class Program
    {
        static void Main(string[] args)
        {

            long iterations = args.Length > 0 && long.TryParse(args[0], out var it) ? it : 100_000_000;
            int threads = args.Length > 1 && int.TryParse(args[1], out var th) ? th : Environment.ProcessorCount;
            threads = 1;
            int betVariant = 0;
            string outputPath = args.Length > 2 ? args[2] : "sim_stats.txt";

            Console.WriteLine($"Running {iterations:N0} spins on {threads} threads...");

            var runner = new AmazonianTrail.Runner.SimulationRunner(outputPath);
            runner.Run(threads, iterations, betVariant);

            //var runner = new AmazonianTrail.Runner.GameRunner(betVariant);
            //double playerbalance = 100000;
            //var record = runner.PlayOneRound(playerbalance, out playerbalance);

            //string json = System.Text.Json.JsonSerializer.Serialize(record,
            //    new System.Text.Json.JsonSerializerOptions { WriteIndented = true });

            //System.IO.File.WriteAllText("round.json", json);
            //Console.WriteLine(System.IO.Path.GetFullPath("round.json"));
            //Console.WriteLine(json);
        }
    }
}
