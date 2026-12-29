using LankaLoan.Domain;
namespace LankaLoan.Application;
public interface ILoanStore
{
    Task<IReadOnlyList<SavedLoan>> ListAsync();
    Task SaveAsync(string name, LoanInput input);
    Task DeleteAsync(long id);
}
