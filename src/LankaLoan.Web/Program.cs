using LankaLoan.Application;
using LankaLoan.Domain;
using LankaLoan.Infrastructure;
using LankaLoan.Web.Components;
var builder=WebApplication.CreateBuilder(args);
if (string.IsNullOrEmpty(builder.Configuration["urls"])) builder.WebHost.UseUrls("http://localhost:5080");
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddSingleton<ILoanStore>(_=>new SqliteLoanStore(builder.Configuration["LoanDb"] ?? Path.Combine(builder.Environment.ContentRootPath,"lankaloan.db")));
var app=builder.Build();
app.UseStaticFiles();
app.UseAntiforgery();
app.MapGet("/api/products",()=>Catalog.Products);
app.MapPost("/api/calculate",(LoanInput input)=>Run(()=>Results.Ok(Calculator.Calculate(input))));
app.MapPost("/api/affordability",(Affordability input)=>Run(()=>Results.Ok(Calculator.Budget(input))));
app.MapPost("/api/export/{format}",(string format,LoanInput input)=>Run(()=>{
    var r=Calculator.Calculate(input);
    return format switch { "pdf"=>Results.File(Exports.Pdf(r),"application/pdf","loan.pdf"),"csv"=>Results.File(Exports.Csv(r),"text/csv","loan.csv"),_=>Results.BadRequest("Unknown format")};
}));
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();
static IResult Run(Func<IResult> action){try{return action();}catch(ArgumentException e){return Results.BadRequest(new{error=e.Message});}}
public partial class Program { }
