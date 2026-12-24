# Changelog

What changed in each version of the LadybugDB .NET packages. The release workflow posts a version's section as its [GitHub release](https://github.com/LadybugDB/ladybug-dotnet/releases).

## 0.24.1

Engine [v0.24.1](https://github.com/LadybugDB/ladybug/releases/tag/v0.24.1), storage version 55.

**Upgrading is one-way.** This version opens databases written by 0.23.1, but once it has written to one, 0.23.1 can no longer open it.

- `Database` now includes the engine's reason when it cannot open a database. This matters more than before: the engine now refuses to open a database whose write-ahead log is damaged in the middle, instead of silently dropping the commits after the damage, and its message says whether and how the data can be recovered.
- `DateTime` and `DateTimeOffset` parameters and `TIMESTAMP_NS` results before 1970 now round down when they carry more digits than the target type, like the engine's own casts. They used to round up.
- On macOS, the engine also finds OpenSSL 3 in MacPorts' `/opt/local/lib`, not only in Homebrew.
- The test suite now runs on .NET 11 as well as .NET 10. Apps on .NET 11 use the `net10.0` build.

## 0.23.1

Engine [v0.23.1](https://github.com/LadybugDB/ladybug/releases/tag/v0.23.1), storage version 53.

- Added `LadybugDB.Native.win-arm64`. The `LadybugDB.Native` meta-package includes it.
- Several connections can now write at the same time by default. Set `SystemConfig.EnableMultiWrites` to `false` to turn this off.
- Opening the same database for writing twice in one process now fails.
- The README now lists what the engine needs on each platform, including OpenSSL 3.

## 0.22.3

Engine [v0.22.3](https://github.com/LadybugDB/ladybug/releases/tag/v0.22.3), storage version 49.

- `byte[]` parameters are now bound as `BLOB`, on their own and inside lists. They used to be bound as a list of `UINT8`.
- Added `SystemConfig.PhysicalPlanPoolPerThread`, the number of reusable query plans each thread keeps per prepared statement.

## 0.19.1

Engine [v0.19.1](https://github.com/LadybugDB/ladybug/releases/tag/v0.19.1), storage version 43.

- Added `Connection.GetPushedSql`, which returns the SQL that a query pushes down to a table function.

## 0.18.2

Engine [v0.18.2](https://github.com/LadybugDB/ladybug/releases/tag/v0.18.2), storage version 42. The first stable release.

- Query parameters can now be lists, including empty ones, and `null`.

## 0.17.0-alpha.1

Engine [v0.17.0](https://github.com/LadybugDB/ladybug/releases/tag/v0.17.0), storage version 41. The first preview of the .NET binding.

- `LadybugDB` for `net10.0` and `netstandard2.0`.
- `LadybugDB.Native` with the engine for Windows x64, Linux x64 and arm64, and macOS x64 and arm64. Each platform is also available as its own `LadybugDB.Native.<rid>` package.
