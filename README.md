# CDQ — Calcul Des Quantités

AutoCAD 2018 / COVADIS 17 add-in for excavation and sand quantity calculation.

**Conçu par : Rahmani Mohamed**

---

## What it does

CDQ works on the **currently open DWG**:

1. Reads one TXT file of points (`Name X Y Z`).
2. Classifies points by name prefix, case-insensitively: `UT`, `BT`, `SA`.
3. Reads the real project axis from the drawing and computes cumulative PK
   by projection and arc length (multi-segment, curves flattened by AutoCAD).
4. Imports UT/BT/SA into dedicated, coloured layers.
5. Builds two independent COVADIS MNTs, clips them to the calculation polygon,
   and runs **COVADIS** `Cubatures par prismes > 2 MNT`:
   - EXCAVATION: UT vs BT
   - SABLE: SA vs BT
6. Keeps the original COVADIS report unchanged.
7. Saves everything under `D:\CUB_YYYY-MM-DD_HHMM\` without overwriting the
   original drawing or previous results.

## Important statement about COVADIS

COVADIS 17 has **no public automation API**. CDQ therefore:

- prepares points/layers/contours automatically,
- shows the exact documented COVADIS menu path and settings,
- lets the operator complete the COVADIS dialog,
- **verifies** the MNT layer and the original report file,
- never re-implements the cubature and never fabricates a report.

An opt-in `Scripted` mode accepts command lines that the site has validated on
its own COVADIS installation. Missing commands produce an explicit error; CDQ
never invents a COVADIS command.

## Requirements

- Windows 10/11 64-bit
- AutoCAD 2018 (R22.0, .NET Framework 4.6)
- COVADIS 17
- .NET Framework 4.6+

## Build

```bat
dotnet build CDQ.sln -c Release
```

The AutoCAD project references `AutoCAD.NET` 22.0.0 from NuGet.

## Tests

```bat
dotnet test tests\CDQ.Core.Tests\CDQ.Core.Tests.csproj -c Release
```

## Install

See [docs/INSTALL.md](docs/INSTALL.md). In short:

```bat
NETLOAD  <path>\CDQ.AutoCAD.dll
CDQ
```

or copy `deploy\CDQ.bundle` to
`%APPDATA%\Autodesk\ApplicationPlugins\CDQ.bundle`.

## Documentation

- [Phase 1 audit](docs/AUDIT_PHASE1.md)
- [Architecture](docs/ARCHITECTURE.md)
- [COVADIS integration](docs/COVADIS_INTEGRATION.md)
- [Installation](docs/INSTALL.md)
- [Testing](docs/TESTING.md)
- [Final report](docs/FINAL_REPORT.md)

## License

Proprietary — © Rahmani Mohamed. All rights reserved.
