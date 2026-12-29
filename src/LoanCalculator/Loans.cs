public record Payment(int Month, decimal Principal, decimal Interest, decimal Balance)
{
    public decimal Amount => Principal + Interest;
}

public record Plan(decimal Amount, decimal Rate, int Months, List<Payment> Schedule)
{
    public decimal TotalInterest => Schedule.Sum(p => p.Interest);
    public decimal TotalPaid => Amount + TotalInterest;
}

public static class Loans
{
    public static decimal Money(decimal value) =>
        Math.Round(value, 2, MidpointRounding.AwayFromZero);

    static void Validate(decimal amount, decimal rate, int months)
    {
        if (amount < 100 || amount > 1_000_000_000m || Money(amount) != amount)
            throw new ArgumentOutOfRangeException(nameof(amount));
        if (rate < 0 || rate > 100 || Math.Round(rate, 4) != rate)
            throw new ArgumentOutOfRangeException(nameof(rate));
        if (months < 1 || months > 480)
            throw new ArgumentOutOfRangeException(nameof(months));
    }

    // A single payment at maturity, with no interim instalments.
    public static decimal Maturity(decimal amount, decimal rate, int months, bool compound)
    {
        Validate(amount, rate, months);
        if (!compound) return Money(amount + amount * rate * months / 1200m);

        decimal balance = amount;
        for (int i = 0; i < months; i++)
            balance += balance * rate / 1200m;
        return Money(balance);
    }

    public static Plan Monthly(decimal amount, decimal rate, int months)
    {
        Validate(amount, rate, months);
        // Discount each future payment back to today. At zero interest
        // each factor is 1, so this also handles interest-free loans.
        var presentValue = new decimal[months + 1];
        for (int i = 0; i < months; i++)
        {
            presentValue[i + 1] = (1 + presentValue[i]) / (1 + rate / 1200m);
        }

        decimal instalment = amount / presentValue[months];
        decimal balance = amount;
        var rows = new List<Payment>();
        for (int month = 1; month <= months; month++)
        {
            decimal interest = Money(balance * rate / 1200m);
            // Round the remaining debt, so cent differences never compound.
            decimal remaining = Money(instalment * presentValue[months - month]);
            decimal principal = balance - remaining;
            balance = remaining;
            rows.Add(new Payment(month, principal, interest, balance));
            if (balance == 0) break;
        }
        return new Plan(amount, rate, months, rows);
    }
}
