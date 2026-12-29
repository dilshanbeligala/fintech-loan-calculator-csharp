using LankaLoan.Domain;
namespace LankaLoan.Application;

public static class Calculator
{
    public static decimal Money(decimal d) => Math.Round(d, 2, MidpointRounding.AwayFromZero);
    static void Require(bool ok, string message) { if (!ok) throw new ArgumentException(message); }
    public static LoanResult Calculate(LoanInput x)
    {
        Require(x.Value >= 100 && x.Value <= 1000000000 && x.Deposit >= 0 && x.Deposit <= x.Value - 100, "Enter a valid amount and down payment (loan at least LKR 100).");
        Require(x.Rate is >= 0 and <= 100 && x.ResetRate is >= 0 and <= 100, "Rates must be between 0 and 100%.");
        Require(x.Months is >= 1 and <= 480, "Loan term must be 1–480 months.");
        Require(x.Fee >= 0 && x.Fee < x.Value-x.Deposit && x.Extra >= 0 && x.Extra <= x.Value && x.SettlementFee >= 0 && x.SettlementFee <= x.Value, "Invalid fee or extra payment.");
        Require(x.ExtraStart >= 1 && x.ExtraStart <= 480 && x.ResetMonth >= 0 && x.ResetMonth <= x.Months, "Invalid start or reset month.");
        Require(x.Method is "reducing" or "flat", "Unknown interest method.");
        Require(x.Method != "flat" || (x.Extra == 0 && x.ResetMonth == 0 && x.SettlementFee == 0), "Flat loans require separate lender settlement terms; disable early repayment and rate reset.");
        Require(new[]{x.Value,x.Deposit,x.Fee,x.Extra,x.SettlementFee}.All(v=>Money(v)==v), "Amounts must have at most two decimal places.");
        var principal = x.Value-x.Deposit;
        var rows = Schedule(x, principal);
        var baseline = x.Extra == 0 ? rows : Schedule(x with { Extra = 0 }, principal);
        decimal interest=rows.Sum(r=>r.Interest), fees=x.Fee+(rows.Count < x.Months ? x.SettlementFee : 0);
        decimal saved=baseline.Sum(r=>r.Interest)-interest;
        return new(principal,rows[0].Payment,interest,principal+interest+fees,fees,rows.Count,saved,saved-(fees-x.Fee),
            Effective(principal-x.Fee,rows,fees-x.Fee),rows);
    }

    static List<Row> Schedule(LoanInput x, decimal principal)
    {
        var result=new List<Row>();
        decimal balance=principal, exactBalance=principal, rate=x.Rate, target=Annuity(principal,rate,x.Months);
        decimal flatTotal=Money(principal*x.Rate*x.Months/1200m), flatAccrued=0;
        for(int m=1;m<=x.Months;m++)
        {
            if(m==x.ResetMonth){rate=x.ResetRate;exactBalance=balance;target=Annuity(balance,rate,x.Months-m+1);}
            decimal interest=x.Method=="flat" ? Money(flatTotal*m/x.Months)-flatAccrued : Money(balance*rate/1200m);
            flatAccrued+=interest;
            // Keep fractional cents internally; round the displayed balance and
            // interest separately to avoid a stalled amortization at small principals.
            decimal theoreticalPrincipal=x.Method=="flat" ? principal/x.Months
                : Math.Clamp(target-exactBalance*rate/1200m,0,exactBalance);
            exactBalance-=theoreticalPrincipal;
            decimal paidPrincipal=x.Method=="flat" ? balance-Money(principal*(x.Months-m)/x.Months)
                : Math.Clamp(balance-Money(exactBalance),0,balance);
            if(m==x.Months) paidPrincipal=balance;
            decimal extra=m>=x.ExtraStart ? Math.Min(x.Extra,balance-paidPrincipal) : 0;
            balance-=paidPrincipal+extra;
            exactBalance=Math.Max(0,exactBalance-extra);
            result.Add(new(m,rate,paidPrincipal+interest+extra,paidPrincipal+extra,interest,extra,balance));
            if(balance==0) break;
        }
        return result;
    }

    public static decimal Annuity(decimal principal, decimal rate, int months)
    {
        decimal pv=0;
        for(int i=0;i<months;i++) pv=(1+pv)/(1+rate/1200m);
        return principal/pv;
    }

    // Annualized internal return on net proceeds and modeled cash flows.
    static decimal? Effective(decimal net, List<Row> rows, decimal finalFee)
    {
        decimal low=0, high=1;
        decimal PV(decimal r){decimal factor=1, pv=0;foreach(var row in rows){factor/=1+r;pv+=(row.Payment+(row.Month==rows.Count?finalFee:0))*factor;}return pv;}
        if(PV(0)<=net) return 0;
        if(PV(high)>net) return null;
        for(int i=0;i<75;i++){decimal mid=(low+high)/2;if(PV(mid)>net)low=mid;else high=mid;}
        decimal annual=1;
        for(int i=0;i<12;i++) annual*=1+(low+high)/2;
        return Money((annual-1)*100);
    }

    public static AffordabilityResult Budget(Affordability a)
    {
        Require(a.Income>0 && a.Income<=1000000000 && a.Expenses>=0 && a.Debt>=0 && a.MonthlyPayment>=0 && a.Expenses<=1000000000 && a.Debt<=1000000000 && a.MonthlyPayment<=1000000000 && a.TargetRatio is >0 and <=100,"Enter valid income, expenses and ratio.");
        decimal left=a.Income-a.Expenses-a.Debt-a.MonthlyPayment;
        decimal available=Math.Max(0,Math.Min(a.Income-a.Expenses-a.Debt,a.Income*a.TargetRatio/100-a.Debt));
        return new(Money(100*(a.Debt+a.MonthlyPayment)/a.Income),Money(left),Money(available),a.MonthlyPayment<=available);
    }
}
