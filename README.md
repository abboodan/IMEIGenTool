# IMEIGenTool

IMEIGenTool is a small Windows Forms utility for generating and validating IMEI numbers.

## Screenshots

![IMEIGenTool empty state](docs/images/imeigentool-empty.png)

![IMEIGenTool generated results](docs/images/imeigentool-generated.png)

## Features

- Validate 15-digit IMEI numbers.
- Complete a 14-digit IMEI base by calculating the check digit.
- Generate one or multiple random IMEI values.
- Generate custom IMEI values from a 12-digit prefix.
- Copy or save generated results as text.

## Project Structure

- `IMEIGenTool/` - WinForms application targeting .NET Framework 4.8.
- `IMEIGenTool/ImeiService.vb` - IMEI checksum, validation, and generation logic.
- `IMEIGenTool.Tests/` - Lightweight console regression tests for IMEI logic.

## Requirements

- Windows
- .NET SDK capable of building .NET Framework 4.8 projects
- .NET Framework 4.8 Developer Pack or Visual Studio with .NET desktop development workload

## Build

```powershell
dotnet build .\IMEIGenTool.sln
```

## Download

Compiled Windows builds are published automatically on every push to `main`.
Open the repository's GitHub Releases page and download the latest `IMEIGenTool-v*.zip` asset.

## Test

```powershell
dotnet run --project .\IMEIGenTool.Tests\IMEIGenTool.Tests.vbproj
```

The test project checks known IMEI checksum behavior so refactors do not change the approved calculation result.

## Notes

- Build outputs and Visual Studio local files are ignored by `.gitignore`.
- The app keeps the established IMEI checksum behavior and only organizes it behind `ImeiService`.
