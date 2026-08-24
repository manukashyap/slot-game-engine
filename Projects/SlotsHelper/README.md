# SlotsHelper

Shared utility library used by all slot game implementations.

## Contents

- **Counters** – Symbol counters for arrays, reels, rows, and full windows.
- **PayIdentification** – Common pay-evaluation algorithms:
  - `ClusterPays`
  - `LinePays`
  - `WaysPays`
  - `ScatterPay`
- **RNG** – Random number generators including an MT19937 implementation (`Mt19937`) and helper utilities (`RngHelper`).

## Targets

- `net10.0`
- `netstandard2.1`

## Usage

Reference `SlotsHelper.csproj` from any game project:

```xml
<ProjectReference Include="..\SlotsHelper\SlotsHelper.csproj" />
```
