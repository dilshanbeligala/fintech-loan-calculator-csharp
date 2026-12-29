static class Checks
{
    static void Expect(bool condition, string name)
    {
        if (!condition) throw new Exception($"Failed: {name}");
    }

    public static void Run()
    {
        var sample = Loans.Monthly(100000m, 12m, 12);
        Expect(sample.Schedule[0].Amount == 8884.88m, "initial payment");
        Expect(sample.TotalInterest == 6618.53m, "interest");
        Expect(sample.TotalPaid == 106618.53m, "repayment");
        Expect(Loans.Maturity(100000m, 12m, 12, false) == 112000m, "simple");
        Expect(Loans.Maturity(100000m, 12m, 12, true) == 112682.50m, "compound");
        Expect(Loans.Monthly(1000, 0, 3).Schedule[1].Amount == 333.34m, "zero rate rounding");
        Expect(Loans.Monthly(1000, 12, 1).TotalPaid == 1010m, "one month");

        foreach (decimal amount in new[] { 100m, 12345.67m, 1000000000m })
        foreach (decimal rate in new[] { 0m, 0.0001m, 12m, 100m })
        foreach (int term in new[] { 1, 3, 12, 360, 480 })
        {
            Plan plan = Loans.Monthly(amount, rate, term);
            Expect(plan.Schedule.Count == term, "term");
            Expect(plan.Schedule[^1].Balance == 0m, "final balance");
            Expect(plan.Schedule.Sum(p => p.Principal) == amount, "principal");
            Expect(plan.Schedule.Sum(p => p.Amount) == plan.TotalPaid, "payment sum");
            Expect(plan.Schedule.All(p => p.Principal >= 0 && p.Interest >= 0 && p.Balance >= 0),
                "nonnegative schedule");
        }

        foreach (var (amount, rate, months) in new[] {
            (0m, 10m, 12), (100.001m, 10m, 12), (100m, -1m, 12),
            (100m, 101m, 12), (100m, 10m, 0), (100m, 10m, 481) })
        {
            try { Loans.Monthly(amount, rate, months); }
            catch (ArgumentOutOfRangeException) { continue; }
            throw new Exception("Invalid terms accepted");
        }
        Console.WriteLine("All loan checks passed.");
    }
}
