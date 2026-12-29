using LankaLoan.Application;
using LankaLoan.Domain;
using LankaLoan.Infrastructure;
using Xunit;
public class LoanTests
{
    [Fact]
    public void ReducingExample()
    {
        var r=Calculator.Calculate(new(100000,0,12,12));
        Assert.Equal(8884.88m,r.FirstPayment);
        Assert.Equal(6618.53m,r.TotalInterest);
        Assert.Equal(106618.53m,r.TotalPaid);
        Assert.Equal(0m,r.Schedule.Last().Balance);
    }

    [Fact]
    public void FlatExample()
    {
        var r=Calculator.Calculate(new(100000,0,12,12,"flat",2500));
        Assert.Equal(12000m,r.TotalInterest);
        Assert.Equal(114500m,r.TotalPaid);
        Assert.True(r.EffectiveRate > 12);
    }

    [Theory]
    [InlineData(0,1)]
    [InlineData(0,480)]
    [InlineData(12,120)]
    [InlineData(100,480)]
    public void Reconciles(int rate,int months)
    {
        foreach(decimal amount in new[]{100m,12345.67m,1000000000m})
        {
            var r=Calculator.Calculate(new(amount,0,rate,months));
            Assert.Equal(amount,r.Schedule.Sum(x=>x.Principal));
            Assert.Equal(r.TotalPaid,r.Schedule.Sum(x=>x.Payment)+r.Fees);
            Assert.Equal(0,r.Schedule.Last().Balance);
            Assert.All(r.Schedule,x=>Assert.True(x.Principal>=0 && x.Balance>=0 && x.Interest>=0));
        }
    }

    [Fact]
    public void ExtraPaymentsReduceCost()
    {
        var x=new LoanInput(1000000,0,12,120);
        var baseline=Calculator.Calculate(x);
        var r=Calculator.Calculate(x with {Extra=10000,SettlementFee=500});
        Assert.True(r.PayoffMonths<baseline.PayoffMonths);
        Assert.Equal(baseline.TotalInterest-r.TotalInterest-500,r.NetSaved);
    }

    [Fact]
    public void RateResetIncreasesPayment()
    {
        var r=Calculator.Calculate(new(1000000,0,12,120,ResetMonth:13,ResetRate:18));
        Assert.Equal(12,r.Schedule[11].Rate);
        Assert.Equal(18,r.Schedule[12].Rate);
        Assert.True(r.Schedule[12].Payment>r.FirstPayment);
    }

    [Fact]
    public void FeesIncreaseEffectiveRate()
    {
        var x=new LoanInput(100000,0,12,12);
        Assert.True(Calculator.Calculate(x with {Fee=3000}).EffectiveRate>Calculator.Calculate(x).EffectiveRate);
    }
    [Fact]
    public void InvalidInputRejected()
    {
        Assert.Throws<ArgumentException>(()=>Calculator.Calculate(new(100,100,12,12)));
        Assert.Throws<ArgumentException>(()=>Calculator.Calculate(new(100000,0,-1,12)));
        Assert.Throws<ArgumentException>(()=>Calculator.Calculate(new(100000,0,12,0)));
        Assert.Throws<ArgumentException>(()=>Calculator.Calculate(new(100000,0,12,12,"flat",Extra:100)));
    }
    [Fact]
    public void Affordability()
    {
        var b=Calculator.Budget(new(200000,80000,20000,50000,40));
        Assert.Equal(35,b.DebtRatio);
        Assert.Equal(60000,b.AvailableForLoan);
        Assert.Equal(50000,b.IncomeLeft);
        Assert.True(b.WithinBudget);
    }
    [Fact]
    public void ExportFormatsAreValid()
    {
        var r=Calculator.Calculate(new(100000,0,12,120));
        Assert.StartsWith("%PDF-1.4",System.Text.Encoding.ASCII.GetString(Exports.Pdf(r)));
        Assert.Contains("/Count 3",System.Text.Encoding.ASCII.GetString(Exports.Pdf(r)));
        Assert.Contains("Month,Annual rate",System.Text.Encoding.UTF8.GetString(Exports.Csv(r)));
        Assert.Equal(r.Schedule.Count+1,System.Text.Encoding.UTF8.GetString(Exports.Csv(r)).Split('\n',StringSplitOptions.RemoveEmptyEntries).Length);
    }
    [Fact]
    public async Task SqlitePersistsAcrossInstances()
    {
        string path=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".db");
        try{
            var store=new SqliteLoanStore(path);var input=new LoanInput();
            await store.SaveAsync("Test",input);
            var reopened=new SqliteLoanStore(path);var row=Assert.Single(await reopened.ListAsync());
            Assert.Equal(input,row.Input);
            await reopened.DeleteAsync(row.Id);Assert.Empty(await store.ListAsync());
        }finally{Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();File.Delete(path);}
    }
}
