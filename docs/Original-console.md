# FinTech Loan Calculator

A C# console project for estimating fixed-rate loans in Sri Lankan rupees.
Uses the .NET 11 SDK and standard library only. No data leaves the console.

## Run

Open a terminal in this folder with the .NET 11 SDK installed.

```sh
dotnet run --project src/LoanCalculator
```

For the built-in checks, including 60 combinations of amounts, rates and terms, run

```sh
dotnet run --project src/LoanCalculator -- --test
```

## Try a loan

Choose 1, then enter 100000, 12 and 12 on separate lines.
The first payment is LKR 8,884.88. It includes LKR 1,000.00 interest
and reduces the balance to LKR 92,115.12. The total repayment is
LKR 106,618.53. Enter A to see every month, Enter to return, or Q to quit.

Choose 2 to compare rates and terms for the same principal. Check both
the average payment and overall cost. A longer term can reduce the
monthly payment while increasing total interest.

## How the calculations work

- Enter LKR 100 to 1,000,000,000 without commas, annual nominal rate 0 to 100 percent
  (up to four decimal places), and 1 to 480 whole months. These are demo limits.
- Monthly loans use end-of-month payments. Divide the annual percentage by 1200
  for the monthly rate. The first loop in Loans.Monthly discounts a stream of
  unit payments. Divide the principal by that value to get the level instalment.
  The second loop rounds each remaining balance and calculates interest on the
  opening balance. Payments can vary by cents. Half cents round up.
- Options 3 and 4 assume no payments before maturity. Simple interest uses the
  original amount throughout. Monthly compounding adds interest to the balance
  each month and rounds only the final result.
- Estimates exclude fees, taxes, insurance, daily accrual and variable rates.
  Lender rounding rules may differ.

Start with Loans.cs for the arithmetic, Program.cs for the menu and validation,
and Checks.cs for worked examples and boundary tests.
