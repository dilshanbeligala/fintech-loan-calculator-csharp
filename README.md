# LankaLoan

Sri Lanka loan planning dashboard • .NET 11 • Blazor Interactive Server • ASP.NET Core minimal API • SQLite

**Live public demo:** https://lankaloan.vercel.app (Vercel Hobby, Blazor WebAssembly)

## Run locally on macOS

Clone this repository or extract the source ZIP. In Terminal, change to its root (the folder containing this README).

```bash
dotnet --version
dotnet restore src/LankaLoan.Web
dotnet run --project src/LankaLoan.Web --urls http://localhost:5080
```

Open http://localhost:5080 in your browser. No Node.js, API keys, cloud account, or database server required. Package restore needs internet access to NuGet. Stop using Ctrl+C. The first run creates lankaloan.db in the Web project.

```bash
dotnet test tests/LankaLoan.Tests
dotnet run --project src/LoanCalculator -- --test
```

The earlier console project is preserved in src/LoanCalculator.

## Architecture

- Domain — immutable loan, schedule, catalog and affordability models.
- Application — decimal computation, validation, storage contract, CSV/PDF writers.
- Infrastructure — parameterized SQLite storage, researched bank catalog.
- Web — responsive interactive Blazor pages and JSON/attachment API.
- Tests — xUnit financial, invalid input, export and real SQLite persistence tests. CI additionally launches the site and tests endpoints.

## Features
Personal, housing, vehicle and business planning; editable principal/down payment, term, interest and fees; flat-rate or reducing-balance estimates; full amortization; recurring extra payments and one prospective rate reset; fixed-term offer comparison; affordability based on a user-selected ratio; saved scenarios; CSV schedule and multipage English PDF; Sinhala/English core interface and light/dark theme. Bank product descriptions, technical error messages and exported reports remain in English.

## Financial assumptions and limitations
Rates are annual nominal percentages; monthly period rate is annual rate/1200. Reducing-balance payments use the present value of monthly end-of-period payments and retain fractional cents internally, rounding displayed principal and interest to cents. A final adjustment may occur. Flat interest is original principal × nominal rate × months/1200, allocated across months. For flat loans, prepayment and reset are disabled because rebating rules vary. Upfront fees are assumed paid on disbursement; settlement fee only enters the model if loan closes before the original term. Effective annual rate is the annualized IRR on modeled net cash flows and does not represent a lender's legally disclosed AER. One manually entered prospective reset recalculates the payment over the remaining term. Actual loans may use daily accrual, different rounding, fees, taxes, insurance, balloon payments, grace periods, or variable reset rules. The application is a planning tool, does not approve loans, and does not handle real accounts or payments.

## Bank catalog
See docs/BANK-RESEARCH.md. Snapshot accessed 2026-12-29; data never refreshes automatically. Where sources disagree or a price is missing, the catalog explains the limitation. Users enter their specific quote manually. All comparisons are hypothetical. No zero-fee assumption is represented as a bank disclosure.

## API
POST /api/calculate (LoanInput JSON), POST /api/affordability (Affordability JSON), GET /api/products, POST /api/export/csv and /api/export/pdf (LoanInput JSON). See docs/API.md.

## Deployment / privacy
Local single-user application. Use loopback only. Stored scenario names and values are shared among users if hosted; do not publish a multi-user deployment until adding authentication, per-user isolation, authorization, HTTPS and abuse/rate controls. Do not store NIC numbers, bank accounts or personal financial records in names. No connection to banks. CI is provided. The public Blazor WebAssembly build and browser preview have been verified on Vercel. The separate ASP.NET Core/SQLite build, xUnit and HTTP tests have not yet been independently verified; see the GitHub Actions results. No paid service was provisioned.

## Public Vercel build

This repository also contains the Blazor WebAssembly application in src/LankaLoan.Public. It reuses the C# calculator, exports and official-source bank catalog. The public frontend has the same planning features; browser-local scenario storage replaces server-side SQLite for this edition. It does not expose the localhost-only API or store visitors' financial scenarios on a server. Browser storage is unencrypted and can be cleared or lost. Use non-sensitive scenario names. The server application, SQLite implementation and API remain available for local/private use.

### Test locally
```bash
dotnet build src/LankaLoan.Web
dotnet test tests/LankaLoan.Tests
dotnet publish src/LankaLoan.Public -c Release -o .publish/public
dotnet run --project src/LankaLoan.Public --urls http://localhost:5081
```
Open http://localhost:5081. Before deploying, test all tabs, both languages/themes, bank rate display, reset/extra payments, saved scenarios and both exports.

### Vercel Git import

Push this repository to GitHub. Import the repository in the personal Hobby workspace at https://vercel.com/new. Keep framework preset Other and root directory the repository root. The checked-in vercel.json provides the SDK build command and static WASM output directory. Vercel's build downloads the official .NET SDK 11.0.101 if needed, restores packages and publishes the WASM assets. Do not enable paid add-ons. After it builds, open the generated URL and test calculations, storage, downloads and mobile layout. If the remote build environment cannot run the SDK installer, publish on your Mac and upload the generated wwwroot folder via a Vercel CLI static project instead.

The public demo is live at https://lankaloan.vercel.app. Keep it on Hobby for personal non-commercial use; check plan limits before enabling additional services.
