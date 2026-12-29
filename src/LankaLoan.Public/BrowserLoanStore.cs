using System.Text.Json;
using LankaLoan.Application;
using LankaLoan.Domain;
using Microsoft.JSInterop;
namespace LankaLoan.Public;

// The public calculator never transfers scenario data to a server.
public sealed class BrowserLoanStore(IJSRuntime js) : ILoanStore
{
    const string Key="lankaloan.scenarios.v1";
    public async Task<IReadOnlyList<SavedLoan>> ListAsync()
    {
        string? json=await js.InvokeAsync<string?>("localStorage.getItem",Key);
        return json is null ? Array.Empty<SavedLoan>() :
          JsonSerializer.Deserialize<List<SavedLoan>>(json) ?? new List<SavedLoan>();
    }
    public async Task SaveAsync(string name,LoanInput input)
    {
        Calculator.Calculate(input);
        if(string.IsNullOrWhiteSpace(name)||name.Length>80) throw new ArgumentException("Name must be 1–80 characters.");
        var existing=(await ListAsync()).ToList();
        if(existing.Count>=100)throw new ArgumentException("Delete a saved scenario before saving another (limit 100).");
        long id=existing.Count==0?1:checked(existing.Max(x=>x.Id)+1);
        existing.Insert(0,new(id,name,input,DateTime.UtcNow.ToString("O")));
        await Write(existing);
    }
    public async Task DeleteAsync(long id)=>await Write((await ListAsync()).Where(x=>x.Id!=id).ToList());
    Task Write(IReadOnlyList<SavedLoan> rows)=>js.InvokeVoidAsync("localStorage.setItem",Key,JsonSerializer.Serialize(rows)).AsTask();
}
