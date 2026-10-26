# .NET 8.0 Upgrade Plan

## Execution Steps

Execute steps below sequentially one by one in the order they are listed.

1. Validate that a .NET 8.0 SDK required for this upgrade is installed on the machine and if not, help to get it installed.
2. Ensure that the SDK version specified in global.json files is compatible with the .NET 8.0 upgrade.
3. Keep `ABLinqDataModel/ABLinqDataModel.csproj` on `net472` and restore its `System.Data.Linq` reference; this LINQ-to-SQL library is not the cross-framework EF model project.
4. Split `ABLinqDataModelSampleModel/ABLinqDataModelSampleModel.csproj` into separate EF Framework and EF Core model projects, following the `ABUtilsEntityFramework.Test` conditional project-reference structure.
5. Upgrade `ABLinqDataModelSampleModel.Test/ABLinqDataModelSampleModel.Test.csproj`.
6. Run unit tests to validate upgrade in `ABLinqDataModelSampleModel.Test/ABLinqDataModelSampleModel.Test.csproj`.

## Settings

This section contains settings and data used by execution steps.

### Excluded projects

No projects are explicitly excluded.

### Aggregate NuGet packages modifications across all selected projects

| Package Name                               | Current Version | New Version                               | Description                                                       |
|:-------------------------------------------|:---------------:|:------------------------------------------|:------------------------------------------------------------------|
| EntityFramework                            |                 | 6.5.2 (net472)                             | EF6 version used by the ABUtils EF Framework model                |
| Microsoft.EntityFrameworkCore.SqlServer    |                 | 5.0.0 (netcoreapp3.1); 8.0.32 (net8.0)    | SQL Server provider versions used by the ABUtils EF Core model    |
| Microsoft.EntityFrameworkCore.Tools        |                 | 5.0.0 (netcoreapp3.1); 8.0.32 (net8.0)    | EF Core tooling versions used by the ABUtils EF Core model        |
| Microsoft.NET.Test.Sdk                     | 16.0.1          | 17.12.0                                   | Test SDK version used by the ABUtils test project                 |
| NUnit                                      | 3.13.1          | 3.14.0 (netcoreapp3.1); 4.3.2 (net472;net8.0) | NUnit versions used by the ABUtils test project               |
| NUnit3TestAdapter                          | 3.17.0          | 4.5.0                                     | Test adapter version used by the ABUtils test project             |
| MSTest.TestAdapter                         | 1.4.0           | 4.5.1                                     | Deprecated package; replace with recommended version              |
| MSTest.TestFramework                       | 1.4.0           | 4.5.1                                     | Deprecated package; replace with recommended version              |
| System.Configuration.ConfigurationManager  |                 | 6.0.0 (netcoreapp3.1); 8.0.0 (net8.0)     | Configuration package versions used by the ABUtils EF Core model  |

### Project upgrade details

#### ABLinqDataModel/ABLinqDataModel.csproj modifications

Project properties changes:
- Keep the existing LINQ-to-SQL library on `net472`; do not target it to `netcoreapp3.1` or `net8.0`.

Other changes:
- Restore the `System.Data.Linq` assembly reference removed during the attempted multi-target upgrade, and verify the library builds for `net472`.

#### ABLinqDataModelSampleModel/ABLinqDataModelSampleModel.csproj modifications

Project properties changes:
- Replace the single sample-model project with `ABLinqDataModelSampleModelEFFramework/ABLinqDataModelSampleModelEFFramework.csproj` targeting `net472` and `ABLinqDataModelSampleModelEFCore/ABLinqDataModelSampleModelEFCore.csproj` targeting `netcoreapp3.1;net8.0`, matching the separate model-project layout used by `ABUtilsEntityFramework.Test`.

NuGet packages changes:
- Add `EntityFramework` version `6.5.2` to the `net472` EF Framework model.
- Add `Microsoft.EntityFrameworkCore.SqlServer` and `Microsoft.EntityFrameworkCore.Tools` version `5.0.0` for `netcoreapp3.1` and version `8.0.32` for `net8.0` to the EF Core model.
- Add `System.Configuration.ConfigurationManager` version `6.0.0` for `netcoreapp3.1` and version `8.0.0` for `net8.0` where required by model configuration.

Other changes:
- Create separate EF6 and EF Core model projects, with framework-specific entity/context implementations and packages; use `ABUtilsEntityFrameworkSampleModelEFFramework` and `ABUtilsEntityFrameworkSampleModelEFCore` as structural references rather than putting both providers in one project.
- Keep the LINQ-to-SQL implementation available only for the legacy `net472` target if required to preserve existing behavior; do not make the EF Core project depend on `System.Data.Linq`.
- Move model sources, generated files, configuration, and project references into their appropriate EF Framework or EF Core project; update the solution and test-project references accordingly.
- Remove the superseded `ABLinqDataModelSampleModel` project from the solution after its sources and functionality are accounted for in the two replacement projects.

#### ABLinqDataModelSampleModel.Test/ABLinqDataModelSampleModel.Test.csproj modifications

Project properties changes:
- Change target frameworks from `net472` to `net472;netcoreapp3.1;net8.0` so tests can exercise each corresponding sample-model implementation.

NuGet packages changes:
- Update `MSTest.TestAdapter` from `1.4.0` to `4.5.1` (deprecated package recommendation).
- Update `MSTest.TestFramework` from `1.4.0` to `4.5.1` (deprecated package recommendation).
- Update `NUnit`, `NUnit3TestAdapter`, and `Microsoft.NET.Test.Sdk` to the framework-conditioned versions listed in the aggregate package table, matching the ABUtils test layout.

Other changes:
- Use conditional project references to select `ABLinqDataModelSampleModelEFFramework` for `net472` and `ABLinqDataModelSampleModelEFCore` for `netcoreapp3.1` and `net8.0`, as in `ABUtilsEntityFramework.Test`.
- Keep the `ABLinqDataModel` project reference conditional to `net472` because it uses LINQ-to-SQL; the EF Core tests must exercise the EF Core sample-model project directly.
- Adapt tests to validate each target-framework-specific model implementation while preserving existing NUnit/MSTest test behavior where applicable.