# FruityClusters

A cluster-pays slot game implementation built on the shared slot engine.

## Features

- Cluster-pays evaluation with cascading collapses and refills
- Base spin and free spin rule sets
- Multiple bet profiles: Base Bet, Ante Bet, Buy 1, Buy 2
- Multi-threaded simulation runner for RTP / volatility analysis
- Dual target:
  - `net10.0` console application
  - `netstandard2.1` library (Unity-compatible, no console harness)

## Run Simulation

```bash
dotnet run -- 10000000 4 sim_stats.txt
```

## Project Dependencies

- `SlotsHelper`
