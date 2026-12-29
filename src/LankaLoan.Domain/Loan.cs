namespace LankaLoan.Domain;

public record LoanInput(decimal Value = 5000000m, decimal Deposit = 1000000m,
    decimal Rate = 12m, int Months = 120, string Method = "reducing",
    decimal Fee = 0m, decimal Extra = 0m, int ExtraStart = 1,
    int ResetMonth = 0, decimal ResetRate = 14m, decimal SettlementFee = 0m);
public record Row(int Month, decimal Rate, decimal Payment, decimal Principal, decimal Interest, decimal Extra, decimal Balance);
public record LoanResult(decimal Principal, decimal FirstPayment, decimal TotalInterest, decimal TotalPaid,
    decimal Fees, int PayoffMonths, decimal InterestSaved, decimal NetSaved, decimal? EffectiveRate, IReadOnlyList<Row> Schedule);
public record Affordability(decimal Income, decimal Expenses, decimal Debt, decimal MonthlyPayment, decimal TargetRatio);
public record AffordabilityResult(decimal DebtRatio, decimal IncomeLeft, decimal AvailableForLoan, bool WithinBudget);
public record BankProduct(string Bank, string Name, string Category, decimal? MinRate, decimal? MaxRate,
    string RateTerms, string Eligibility, string FeeTerms, string RateUrl, string ProductUrl, string? FeeUrl, string Checked,
    string? Effective, int? MinMonths = null, int? MaxMonths = null, decimal? MaxAmount = null, decimal? MinAmount = null);
public record SavedLoan(long Id, string Name, LoanInput Input, string Created);
