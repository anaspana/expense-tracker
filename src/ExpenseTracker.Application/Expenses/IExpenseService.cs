namespace ExpenseTracker.Application.Expenses;

public interface IExpenseService
{
    Task<List<ExpenseDto>> GetAllAsync(CancellationToken ct = default);
    Task<ExpenseDto> GetByIdAsync(int id, CancellationToken ct = default);
    Task<ExpenseDto> CreateAsync(ExpenseRequest request, CancellationToken ct = default);
    Task UpdateAsync(int id, ExpenseRequest request, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}