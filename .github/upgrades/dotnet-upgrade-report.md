# .NET 8 Upgrade Report

## Project target framework modifications

| Project name          | Old Target Framework | New Target Framework              | Commits   |
|:----------------------|:-------------------:|:---------------------------------:|:---------:|
| ABLinqDataModel.csproj | net472              | net472;netcoreapp3.1;net8.0        | 4aac598d  |

## Project feature upgrades

### ABLinqDataModel

The project file was changed to target `net472;netcoreapp3.1;net8.0`. The upgrade tool also removed assembly references to `Microsoft.CSharp`, `System.Data.DataSetExtensions`, and `System.Data.Linq`, and made several attempts to adjust `using` directives in repository source files.

Validation failed for `net8.0`: the repository implementation uses `System.Data.Linq` and `DataContext`, which are unavailable in the .NET Core 3.1 and .NET 8 target frameworks. A NuGet search for `System.Data.Linq` returned no package. No compatible replacement backend has been implemented, so the project and remaining plan steps are not validated or complete.

## All commits

| Commit ID | Description |
|:---------:|:------------|
| e203d4ca | Remove `System.Data.Linq` using directive after unresolved namespace/type detection in `GenericLinqDataModelRepository.Remove.cs` |
| 4aac598d | Expand target frameworks in `ABLinqDataModel.csproj` |
| 07499a9c | Remove unavailable `System.Data.Linq` using directive after upgrade error detection |
| 7e0efd82 | Remove assembly references from `ABLinqDataModel.csproj` |
| a8e5485f | Remove unavailable `System.Data.Linq` and `LinqToDB` using directives after error detection |
| f3948bb0 | Add conditional `System.Data.Linq`/`LinqToDB` using directives |
| a31499a6 | Add `System.Data.Linq` using directive for `DataContext` |

## Next steps

- Decide whether to port the generic repository to EF Core for `netcoreapp3.1` and `net8.0` while preserving the LINQ-to-SQL implementation for `net472`, or revise the target-framework scope. Once that blocker is resolved, the remaining project-splitting, test-project, and test-run steps can continue.
- Token counts and execution cost were not provided by the available tooling.