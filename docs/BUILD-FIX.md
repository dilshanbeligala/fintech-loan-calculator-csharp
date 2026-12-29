# Build corrections (2026-12-29)

- Added RateText, handling fixed figures, ranges, minimum-only, maximum-only and missing quotes.
- Wrapped JS interop for downloads and deletion in exception handlers.
- Explicitly referenced SQLitePCLRaw.bundle_e_sqlite3 3.0.4, which switches the native dependency to SourceGear.sqlite3 >= 3.53.3, above the affected SQLite version threshold (<3.50.2).
- Advisory: https://github.com/advisories/GHSA-2m69-gcr7-jv3q
- Package: https://www.nuget.org/packages/SQLitePCLRaw.bundle_e_sqlite3/3.0.4

After restore, run dotnet list src/LankaLoan.Web package --vulnerable --include-transitive, then dotnet build src/LankaLoan.Web. The actual dependency resolution and build have not yet been verified in this workspace.
