using System.Text.Json;
using LankaLoan.Application;
using LankaLoan.Domain;
using Microsoft.Data.Sqlite;
namespace LankaLoan.Infrastructure;
public class SqliteLoanStore : ILoanStore
{
    private readonly string connection;
    public SqliteLoanStore(string file)
    {
        connection=new SqliteConnectionStringBuilder{DataSource=file}.ToString();
        using var db=new SqliteConnection(connection);db.Open();
        using var cmd=db.CreateCommand();cmd.CommandText="CREATE TABLE IF NOT EXISTS loans(id INTEGER PRIMARY KEY, name TEXT NOT NULL, input TEXT NOT NULL, created TEXT NOT NULL);";cmd.ExecuteNonQuery();
    }
    public async Task<IReadOnlyList<SavedLoan>> ListAsync()
    {
        var list=new List<SavedLoan>();
        await using var db=new SqliteConnection(connection);await db.OpenAsync();
        await using var cmd=db.CreateCommand();cmd.CommandText="SELECT id,name,input,created FROM loans ORDER BY id DESC LIMIT 100";
        await using var r=await cmd.ExecuteReaderAsync();
        while(await r.ReadAsync()) list.Add(new(r.GetInt64(0),r.GetString(1),JsonSerializer.Deserialize<LoanInput>(r.GetString(2))!,r.GetString(3)));
        return list;
    }
    public async Task SaveAsync(string name, LoanInput input)
    {
        Calculator.Calculate(input);
        if(string.IsNullOrWhiteSpace(name)||name.Length>80) throw new ArgumentException("Name must be 1–80 characters.");
        await using var db=new SqliteConnection(connection);await db.OpenAsync();
        await using var cmd=db.CreateCommand();cmd.CommandText="INSERT INTO loans(name,input,created) VALUES ($name,$input,$created)";
        cmd.Parameters.AddWithValue("$name",name);cmd.Parameters.AddWithValue("$input",JsonSerializer.Serialize(input));cmd.Parameters.AddWithValue("$created",DateTime.UtcNow.ToString("O"));
        await cmd.ExecuteNonQueryAsync();
    }
    public async Task DeleteAsync(long id)
    {
        await using var db=new SqliteConnection(connection);await db.OpenAsync();
        await using var cmd=db.CreateCommand();cmd.CommandText="DELETE FROM loans WHERE id=$id";cmd.Parameters.AddWithValue("$id",id);await cmd.ExecuteNonQueryAsync();
    }
}
