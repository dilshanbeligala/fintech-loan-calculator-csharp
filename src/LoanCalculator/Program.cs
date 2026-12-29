using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
if (args.Contains("--test"))
{
    Checks.Run();
    return;
}

Console.WriteLine("LKR LOAN CALCULATOR  |  Estimates exclude fees and insurance");
Console.WriteLine("Use a decimal point and omit thousands separators. Enter Q to quit.");
try
{
    while (true)
    {
        Console.WriteLine("\n1  Monthly repayments    2  Compare two offers");
        Console.WriteLine("3  Simple interest       4  Monthly compound interest    Q  Quit");
        string choice = Ask("Choose an option");
        if (choice is not ("1" or "2" or "3" or "4")) continue;

        decimal amount = Number("Principal in LKR", 100, 1_000_000_000, 2);
        if (choice is "3" or "4")
        {
            decimal total = Loans.Maturity(amount, Rate(), Months(), choice == "4");
            Console.WriteLine($"Single payment at maturity   LKR {total:N2}");
            Console.WriteLine($"Interest                     LKR {total - amount:N2}");
            continue;
        }

        Plan a = Offer("A", amount);
        Show("A", a);
        Plan? b = null;
        if (choice == "2")
        {
            b = Offer("B", amount);
            Show("B", b);
            Difference("Total repayment", a.TotalPaid, b.TotalPaid);
            Difference("Average monthly payment", a.TotalPaid / a.Months, b.TotalPaid / b.Months);
        }
        while (true)
        {
            string option = Ask(b is null ? "A for schedule, Enter for menu" :
                "A or B for schedule, Enter for menu");
            if (option == "") break;
            if (option == "A") PrintSchedule(a);
            else if (option == "B" && b != null) PrintSchedule(b);
            else Console.WriteLine("Choose a displayed offer.");
        }
    }
}
catch (EndOfStreamException) { Console.WriteLine("Goodbye."); }

static string Ask(string label)
{
    Console.Write($"{label}: ");
    string? answer = Console.ReadLine()?.Trim().ToUpperInvariant();
    if (answer is null or "Q") throw new EndOfStreamException();
    return answer;
}

static decimal Number(string label, decimal min, decimal max, int places)
{
    while (true)
    {
        string input = Ask(label);
        if (input.Length <= 20 && decimal.TryParse(input, NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture, out decimal value) && value >= min && value <= max
            && Math.Round(value, places) == value) return value;
        Console.WriteLine($"Enter {min} to {max} with up to {places} decimal places.");
    }
}

static decimal Rate() => Number("Annual interest rate (%)", 0, 100, 4);
static int Months() => (int)Number("Term in months", 1, 480, 0);

static Plan Offer(string name, decimal amount)
{
    Console.WriteLine($"\nOffer {name}  |  Fixed rate, reducing balance");
    return Loans.Monthly(amount, Rate(), Months());
}

static void Show(string name, Plan plan)
{
    Console.WriteLine($"\n{name}  |  LKR {plan.Amount:N2} at {plan.Rate}% for {plan.Months} months");
    Console.WriteLine($"Average monthly payment   {Loans.Money(plan.TotalPaid / plan.Months),20:N2}");
    Console.WriteLine($"First payment             {plan.Schedule[0].Amount,20:N2}");
    Console.WriteLine($"Final payment             {plan.Schedule[^1].Amount,20:N2}");
    Console.WriteLine($"Total interest            {plan.TotalInterest,20:N2}");
    Console.WriteLine($"Total repayment           {plan.TotalPaid,20:N2}");
}

static void Difference(string label, decimal a, decimal b)
{
    decimal difference = Loans.Money(a) - Loans.Money(b);
    if (difference == 0) Console.WriteLine($"{label} is equal.");
    else Console.WriteLine($"{label} is LKR {Math.Abs(difference):N2} lower for {(difference < 0 ? "A" : "B")}.");
}

static void PrintSchedule(Plan plan)
{
    Console.WriteLine("\nMonth          Payment        Principal         Interest          Balance  (LKR)");
    foreach (var row in plan.Schedule)
        Console.WriteLine($"{row.Month,5} {row.Amount,16:N2} {row.Principal,16:N2} {row.Interest,16:N2} {row.Balance,16:N2}");
}
