# AmazonianTrail

A cascade-style slot game implementation built on the shared slot engine.

## Features

- Cascading reels with collapse and refill mechanics
- Base spin and free spin rule sets
- Bet profiles: Base Bet, Ante Bet, Buy Features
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
