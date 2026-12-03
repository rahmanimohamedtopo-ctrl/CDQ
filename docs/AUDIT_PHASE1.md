# CDQ — Phase 1 Audit

**Project:** CDQ — Calcul Des Quantités
**Author:** Rahmani Mohamed
**Repository:** https://github.com/rahmanimohamedtopo-ctrl/CDQ
**Audit date:** 2026-12-03
**Audit host:** Termux / Android aarch64 (no AutoCAD, no COVADIS)

---

## 1. Repository state at audit start

| Item | Finding |
|---|---|
| Working directory | `~/CDQ` |
| Git branch | `main` |
| Commits | none (empty repository) |
| Remote | `origin https://github.com/rahmanimohamedtopo-ctrl/CDQ.git` |
| GitHub repo | empty, default branch not yet created |
| `gh` authentication | authenticated as `rahmanimohamedtopo-ctrl` with `repo` and `workflow` scopes |
| Old project | `~/CALCUL_DES_QUANTITES` exists and was **only read**, never modified |

The old project is a standalone WinForms application (net48) with useful
algorithms (TXT parsing, axis projection, TIN, polygon geometry). It is **not**
an AutoCAD plug-in. CDQ is a new, independent project.

---

## 2. Build environment available in Termux

| Tool | Status |
|---|---|
| OS / architecture | Android 12, Linux 5.4, aarch64 |
| .NET SDK | **8.0.134 installed** (`dotnet` works) |
| Git | available |
| GitHub CLI | available and authenticated |
| Python | 3.14.8 |
| Node | 26.12.1 |
| AutoCAD / COVADIS | **absent** (Windows-only software) |
| Windows / MSBuild / Visual Studio | **absent** |

Consequence: CDQ's domain library and its unit tests can be built and executed
here. The AutoCAD plug-in can be **compiled** here against the Autodesk managed
API metadata, but it **cannot be loaded or executed** here. Real integration
testing requires AutoCAD 2018 + COVADIS 17 on Windows.

---

## 3. AutoCAD 2018 technical compatibility (verified)

Source: Autodesk "About Managed .NET Compatibility" and "Which Edition of
Microsoft Visual Studio to Use (.NET)".

| Item | Verified value |
|---|---|
| AutoCAD release | 2018 (R22.0) |
| .NET Framework | **4.6** |
| ObjectARX SDK | ObjectARX 2018 |
| Visual Studio | VS 2015 Update 3 |
| Managed API assemblies | `AcCoreMgd.dll`, `AcDbMgd.dll`, `AcMgd.dll` (plus `AcWindows`, `AcCui`, ...) |
| DWG format | AC1032 |
| Secure load | `SECURELOAD` = 1/2, install under a `TRUSTEDPATHS` folder |

The Autodesk-published NuGet package **`AutoCAD.NET` version `22.0.0`** is
described as *"AutoCAD 2018 .Net API for 64-bit release"* and ships
`lib/net46/*.dll` (AcMgd, AcCoreMgd via `AutoCAD.NET.Core`, AcWindows, AcCui,
AcDx, AcMr, AcTcMgd, AdUIMgd, AdUiPalettes, AdWindows). This makes a real
Windows CI build possible without a local AutoCAD installation.

**Decision:** the plug-in targets `net46`, references `AutoCAD.NET` 22.0.0,
and is built as a class library loaded with `NETLOAD` or an Autoloader bundle.

---

## 4. COVADIS 17 compatibility (verified vs. assumptions)

### Verified facts

- COVADIS is a French AutoCAD add-on by Géomensura / Sogelink.
- COVADIS 17 is designed to run inside AutoCAD (menu bar `COVADIS 2D`,
  `COVADIS 3D`, `COVADIS VRD`, ...).
- The documented MNT workflow is:
  `COVADIS 3D > ANCIENS MODULES > CALCUL DE M.N.T. > CALCUL ET DESSIN DE M.N.T.`
  (for COVADIS ≥ 14).
- The documented clipping workflow is:
  `COVADIS 3D > ANALYSE DU RELIEF > DÉCOUPAGE DE MNT (CLIPPING)`.
- The documented cubature workflow is:
  `COVADIS 3D > CUBATURES PAR PRISMES > 2 MNT`, with an optional closed
  contour and an optional "fichier récapitulatif" report.
- Cubature between two MNTs requires both MNTs to be triangulated first
  (the mission's warning is correct).
- MNTs are identified by their face layer; two independent MNTs can coexist in
  the same DWG on two different layers.
- The order of the two MNTs determines déblai/remblai: CDQ therefore always
  passes **UT then BT** for EXCAVATION and **SA then BT** for SABLE.
- Older COVADIS manuals document internal command-line names such as
  `_CovaContMNT`, `_CovaMNT`, `_CovaMNTE`, `_CovaEnregSansCovadis`.
  These are **legacy/undocumented** and their prompts differ between versions.

### Assumptions that must NOT be treated as facts

- No public COVADIS .NET API / SDK was found. A public software directory
  explicitly lists COVADIS "API et personnalisation: Non disponible".
- The dialog sequence, control names and exact command-line prompts of
  COVADIS 17 are not publicly documented. They may also vary with the
  language and the installed modules.
- Therefore CDQ **must not invent** a COVADIS command sequence, and must not
  replace COVADIS with its own cubature engine.

### Consequence for the design

CDQ uses a **COVADIS driver with two modes**:

1. **Manual (default, safe):** CDQ imports points and prepares layers, then
   displays the exact documented COVADIS menu path and settings. The operator
   performs the COVADIS dialog. CDQ then **verifies the result** (MNT layer
   exists, original report file exists) and continues. The report is copied
   unchanged.
2. **Scripted (opt-in):** the site can provide its own validated COVADIS
   command lines in a configuration file. If a command is missing, CDQ stops
   with an explicit error instead of inventing one.

This keeps COVADIS as the calculation engine and its report as the original
deliverable. Full dialog automation via Windows UI Automation is technically
possible but cannot be validated without a Windows + AutoCAD + COVADIS 17
machine; it is therefore not claimed as tested.

---

## 5. What can be automated and tested here

| Capability | Status |
|---|---|
| TXT parsing (`Name X Y Z`), classification UT/BT/SA | implemented + unit tested |
| Preservation of original names and coordinate tokens | implemented + unit tested |
| Multi-segment axis, cumulative PK projection | implemented + unit tested |
| Polygon validation and point-in-polygon | implemented + unit tested |
| Folder layout `CUB_YYYY-MM-DD_HHMM`, collision safety | implemented + unit tested |
| Point TXT export without reformatting | implemented + unit tested |
| COVADIS plan construction and verification rules | implemented + unit tested |
| AutoCAD layer/point insertion, axis/polygon selection | implemented (compile-verified only) |
| COVADIS MNT / clipping / cubature execution | manual-assisted by design; needs Windows validation |
| Saving a DWG copy without overwriting the original | implemented (compile-verified only) |
| Real end-to-end run in AutoCAD 2018 + COVADIS 17 | **not executed here**; documented as pending |

---

## 6. Risks and mitigations

| Risk | Mitigation |
|---|---|
| COVADIS dialog wording/version differences | Manual mode + result verification; no invented commands |
| `SECURELOAD` blocks the DLL | install in a `TRUSTEDPATHS` folder; documented |
| AutoCAD 2018 is 64-bit only | build `AnyCPU`/x64, `net46` |
| `D:\` absent or read-only | configurable output root; clear error message |
| Two MNTs on the same drawing | dedicated `CDQ_MNT_*` layers, verified before cubature |
| Accidental deletion of office data | registry of created handles/layers; cleanup only those; working copy saved separately |
| COVADIS report overwritten | report path is inside the unique CUB folder; copied with collision-safe naming |

---

## 7. Phase 1 conclusion

- The target stack is confirmed: **AutoCAD 2018 / .NET Framework 4.6 /
  AutoCAD.NET 22.0.0**.
- A real, buildable AutoCAD plug-in is feasible.
- COVADIS has no public API; the only honest automation is command/dialog
  driven. CDQ implements a manual-assisted, verified COVADIS workflow by
  default, with an opt-in scripted mode.
- The domain layer is implemented and tested locally (41 tests passing at the
  time of this audit).
- End-to-end validation inside AutoCAD 2018 + COVADIS 17 remains to be done on
  a Windows machine and will be reported as such.
