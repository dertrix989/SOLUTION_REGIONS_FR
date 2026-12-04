# SOLUTION_REGIONS_FR: French regions explorer (WPF)

A WPF application that shows the departments of each French region and the cities of each department.
Clicking a city shows its details: GPS latitude and longitude, INSEE code and postcode.

> School project carried out as part of the BTS SIO curriculum. The original repository is hosted on Azure DevOps; this is a public mirror.

## Features
- Regions → departments → cities navigation in list boxes
- City details: latitude, longitude, INSEE code and postcode
- Custom styling: gradient backgrounds, borders and spacing

## Solution structure
| Project | Role |
|---|---|
| `LIB_BDD_REGIONS` | Data library that loads the regions, departments and cities from JSON files |
| `API_REGIONS_FRANCE` | WPF user interface |
| `TEST_LIB` | Console test project for the library |

## Tech stack
C# / .NET 10 · WPF · JSON

## Getting started
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2022 (17.14+) or later, with the *.NET desktop development* workload (to open the `.slnx` solution)

```bash
git clone https://github.com/dertrix989/SOLUTION_REGIONS_FR.git
cd SOLUTION_REGIONS_FR
dotnet run --project API_REGIONS_FRANCE
```

**Author:** Maoris Fernandez, BTS SIO student (SLAM option, software development), Lycée CCI du Gard, Nîmes, France.
