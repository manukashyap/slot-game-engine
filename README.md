# Slot Game Engine

> Initial exploration into a slot game engine with Unity rendering.

A modular C# slot game engine built for high-performance simulations and dual-target deployments (.NET 10 console and .NET Standard 2.1 / Unity-compatible libraries).

## Repository Structure

```
slot-game-engine/
├── Projects/
│   ├── Projects.slnx          # Solution file
│   ├── SlotsHelper/           # Shared math & utility library
│   ├── FruityClusters/        # Sample cluster-pays slot game
│   └── AmazonianTrail/        # Sample cascade slot game
└── README.md
```

## Projects

| Project | Type | Description |
|---------|------|-------------|
| **SlotsHelper** | Class library | Shared primitives for RNG, window counters, and pay identification (cluster, line, ways, scatter). |
| **FruityClusters** | Console + Library | A cluster-pays slot with cascading reels, free spins, and multi-buy profiles. |
| **AmazonianTrail** | Console + Library | A cascade-style slot with ante/buy features and simulation harness. |

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/) (for console simulations)
- Any IDE that supports C# / .NET (Visual Studio, VS Code, Rider)

## Build

From the `Projects` folder:

```bash
cd Projects
dotnet build
```

## Run a Simulation

```bash
cd Projects/FruityClusters
dotnet run -- 10000000 4 sim_stats.txt
```

Arguments: `iterations threads outputFile`

## Unity / .NET Standard 2.1

Each game project builds as a library under `netstandard2.1` by removing the console harness (`Program.cs`, `SimulationRunner.cs`, stats printers) from that target. Reference the compiled `netstandard2.1` assembly in Unity or other .NET Standard hosts.

## License

See [LICENSE](./LICENSE).
