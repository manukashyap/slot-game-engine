# Projects

This folder contains the main Visual Studio solution and all C# projects for the slot game engine.

## Solution: `Projects.slnx`

| Project | Path | Type |
|---------|------|------|
| AmazonianTrail | `AmazonianTrail/AmazonianTrail.csproj` | Console + netstandard2.1 Library |
| FruityClusters | `FruityClusters/FruityClusters.csproj` | Console + netstandard2.1 Library |
| SlotsHelper | `SlotsHelper/SlotsHelper.csproj` | Class Library |

## Build Everything

```bash
dotnet build
```

## Run Tests

When tests are added, run:

```bash
dotnet test
```

## Project Layout Convention

Each game project follows the same folder structure:

- `ConfigHandler/` – Game configuration & paytables
- `Factory/` – Game object construction
- `Frames/` – Grid / frame recording
- `FreeSpins/` – Free spin round logic
- `ProfileHandler/` – Bet profiles (base, ante, buy features)
- `Round/` – Core round engine, cascade handling, results
- `Rules/` – Round rules for base and free spins
- `Runner/` – Game runner & simulation harness
- `Stats/` – Simulation statistics & output
- `WindowHandler/` – Reel window generation & cascade refill
