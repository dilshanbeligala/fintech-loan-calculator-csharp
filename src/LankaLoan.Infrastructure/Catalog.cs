using LankaLoan.Domain;
namespace LankaLoan.Infrastructure;
public static class Catalog
{
    const string P="https://www.peoplesbank.lk/";
    const string PF=P+"wp-content/uploads/2026/10/LOAN-Processing-Fee-English.pdf";
    const string Retail="New retail facilities: up to LKR 5m, 0.6% (LKR 2,000–25,000); above 5m through 10m, LKR 30,000; above 10m, LKR 45,000. Confirm applicability and other fees.";
    const string N="https://www.nsb.lk/";
    const string D="https://www.dfcc.lk/digital-banking/personal-digital-banking/rates-and-tariff?tab=lending_rates";
    const string C="https://www.combank.lk/";
    const string Check="2026-12-29";
    public static IReadOnlyList<BankProduct> Products {get;} = new BankProduct[]
    {
        new("People's Bank","Personal loans","personal",13,15,"General tariff range; product-specific quotes may differ.","Ask for applicable scheme; income and credit assessment apply.",Retail,P+"loan_rates/",P+"quick-easy-loans-a-c-en/",PF,Check,null),
        new("People's Bank","Jayaniwasa","housing",13,15.5m,"Product page range; variable options exist. General housing tariff differs (12.5–15.5%).","Regular income from employment or business; security may include property or guarantors.",Retail,P+"housing-loans/",P+"housing-loans/",PF,Check,null,1,240),
        new("People's Bank","Auto Loan","vehicle",13.5m,15,"Product page range; general vehicle tariff differs (12.5–14%).","Employees, professionals, entrepreneurs or retirees; vehicle mortgage.",Retail,P+"vehicle-loans-en/",P+"vehicle-loans-en/",PF,Check,null,1,96),
        new("People's Bank","Business loans","business",14,17,"General business tariff; confirm fixed or floating basis.","Assessment of repayment capacity and security; scheme dependent.","Commercial new facilities up to LKR 200m: 0.8%, minimum LKR 500, maximum LKR 200,000; confirm category and other fees.",P+"loan_rates/",P+"commercial-credit/",PF,Check,null),
        new("NSB","General housing — full-term fixed up to 10 years","housing",13,13,"Full-term fixed, property mortgage.","Property security; individual assessment.","Request current written fee quote.",N+"lending-rates/",N+"loans_advances/housing/",null,Check,"2026-06-02",1,120),
        new("NSB","General housing — full-term fixed over 10 years","housing",14,14,"Full-term fixed, property mortgage.","Property security; individual assessment.","Request current written fee quote.",N+"lending-rates/",N+"loans_advances/housing/",null,Check,"2026-06-02",121),
        new("NSB","First homeowner — initial rate only","housing",9.5m,9.5m,"Fixed first 3 years, then reviewed every 6 months; amount up to 5m.","First homeowner; age and repayment capacity/DTA policy apply.","Request current written fee quote.",N+"lending-rates/",N+"loans_advances/1st-home-owner-loan/",null,Check,"2026-06-02",null,null,5000000),
        new("DFCC","Standard housing fixed","housing",13.25m,16,"Published range across 2–20 year terms; confirm exact tenure rate.","Standard category; lender assessment.","Fee quote required.",D,D,null,Check,null,24,240),
        new("DFCC","Salary Partner — 3 years","personal",null,16,"Published maximum only; confirm actual rate.","Salary Partner category; bank assessment.","Fee quote required.",D,D,null,Check,null,36,36),
        new("DFCC","Auto — 3 years","vehicle",null,14.25m,"Maximum published rate only; confirm structure and rollover terms.","Confirmed employees with income at least LKR 100,000 or professionals in practice at least six months.", "Fee quote required.",D,"https://www.dfcc.lk/personal/auto-loan",null,Check,null,36,36),
        new("Commercial Bank","Personal loan","personal",null,null,"Exact rate unavailable in retrieved tariff; obtain quote.","Permanent salaried applicant age 18–60, net income at least LKR 75,000; one year in current job and six months account credit history.","Fee quote required.",C+"rates-tariff",C+"downloads/file/214/personal-loans",null,Check,null),
        new("Commercial Bank","Home loan","housing",null,null,"Exact rate unavailable in retrieved tariff; obtain quote.","Net monthly income at least LKR 40,000; typically 20 years for employees or 10 for business customers.","Fee quote required.",C+"rates-tariff",C+"personal-banking/loans/home-loans",null,Check,null,1,240,null,500000)
    };
}
