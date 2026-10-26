# .NET 8.0 Upgrade Plan

## Execution Steps

Execute steps below sequentially one by one in the order they are listed.

1. Validate that a .NET 8.0 SDK required for this upgrade is installed on the machine and if not, help to get it installed.
2. Ensure that the SDK version specified in global.json files is compatible with the .NET 8.0 upgrade.
3. Upgrade `ABLinqDataModel/ABLinqDataModel.csproj`.
4. Upgrade `ABLinqDataModelSampleModel/ABLinqDataModelSampleModel.csproj`, including splitting the sample model into the EF Core and EF Framework projects described below.
5. Upgrade `ABLinqDataModelSampleModel.Test/ABLinqDataModelSampleModel.Test.csproj`.
6. Run unit tests to validate upgrade in `ABLinqDataModelSampleModel.Test/ABLinqDataModelSampleModel.Test.csproj`.

## Settings

This section contains settings and data used by execution steps.

### Excluded projects

No projects are explicitly excluded.

### Aggregate NuGet packages modifications across all selected projects

| Package Name                               | Current Version | New Version                               | Description                                                       |
|:-------------------------------------------|:---------------:|:------------------------------------------|:------------------------------------------------------------------|
| EntityFramework                            |                 | 6.0.0 (net472)                            | EF Framework reference layout/version from DGDataModel reference  |
| Microsoft.EntityFrameworkCore              |                 | 5.0.0 (netcoreapp3.1); 8.0.0 (net8.0)     | EF Core package versions aligned to each target framework         |
| Microsoft.EntityFrameworkCore.SqlServer    |                 | 5.0.0 (netcoreapp3.1); 8.0.0 (net8.0)     | SQL Server provider aligned to each target framework              |
| Microsoft.EntityFrameworkCore.Tools        |                 | 5.0.0 (netcoreapp3.1); 8.0.0 (net8.0)     | EF Core tooling aligned to each target framework                  |
| MSTest.TestAdapter                         | 1.4.0           | 4.5.1                                     | Deprecated package; replace with recommended version              |
| MSTest.TestFramework                       | 1.4.0           | 4.5.1                                     | Deprecated package; replace with recommended version              |
| System.Configuration.ConfigurationManager  |                 | 5.0.0 (netcoreapp3.1); 8.0.0 (net8.0)     | Configuration package versions aligned to target frameworks       |

### Project upgrade details

#### ABLinqDataModel/ABLinqDataModel.csproj modifications

Project properties changes:
- Change target frameworks from `net472` to `net472;netcoreapp3.1;net8.0`.

Other changes:
- Keep framework-specific references conditional by target framework. Verify the LINQ-to-SQL APIs used by the library build for each requested target; if an API is not supported on `netcoreapp3.1` or `net8.0`, resolve that compatibility issue without removing the `net472` target.

#### ABLinqDataModelSampleModel/ABLinqDataModelSampleModel.csproj modifications

Project properties changes:
- Replace the single `net472` sample model project with `ABLinqDataModelSampleModelEFFramework/ABLinqDataModelSampleModelEFFramework.csproj` targeting `net472` and `ABLinqDataModelSampleModelEFCore/ABLinqDataModelSampleModelEFCore.csproj` targeting `netcoreapp3.1;net8.0`.

NuGet packages changes:
- Add `EntityFramework` version `6.0.0` to the `net472` EF Framework sample model, following the supplied DGDataModel reference layout.
- Add `Microsoft.EntityFrameworkCore`, `Microsoft.EntityFrameworkCore.SqlServer`, and `Microsoft.EntityFrameworkCore.Tools` version `5.0.0` for `netcoreapp3.1` and version `8.0.0` for `net8.0` to the EF Core sample model.
- Add `System.Configuration.ConfigurationManager` version `5.0.0` for `netcoreapp3.1` and version `8.0.0` for `net8.0` where required by the model configuration.

Other changes:
- Preserve the existing DBML/LINQ-to-SQL model implementation in the `net472` EF Framework project, and create the EF Core model implementation in the EF Core project based on the supplied DGDataModel sample-project structure.
- Move model sources, generated files, configuration, and project references into their appropriate EF Framework or EF Core project; update the solution and test-project references accordingly.
- Remove the superseded `ABLinqDataModelSampleModel` project from the solution after its sources and functionality are accounted for in the two replacement projects.

#### ABLinqDataModelSampleModel.Test/ABLinqDataModelSampleModel.Test.csproj modifications

Project properties changes:
- Change target frameworks from `net472` to `net472;netcoreapp3.1;net8.0` so tests can exercise each corresponding sample-model implementation.

NuGet packages changes:
- Update `MSTest.TestAdapter` from `1.4.0` to `4.5.1` (deprecated package recommendation).
- Update `MSTest.TestFramework` from `1.4.0` to `4.5.1` (deprecated package recommendation).

Other changes:
- Use conditional project references to select `ABLinqDataModelSampleModelEFFramework` for `net472` and `ABLinqDataModelSampleModelEFCore` for `netcoreapp3.1` and `net8.0`.
- Adapt tests to validate each target-framework-specific model implementation while preserving existing NUnit/MSTest test behavior where applicable.