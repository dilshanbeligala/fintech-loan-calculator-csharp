using LankaLoan.Application;
using LankaLoan.Public;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder=WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.Services.AddScoped<ILoanStore,BrowserLoanStore>();
await builder.Build().RunAsync();
