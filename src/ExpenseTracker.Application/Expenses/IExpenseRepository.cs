using ExpenseTracker.Domain.Entities;

namespace ExpenseTracker.Application.Expenses;

public interface IExpenseRepository
{
    Task<List<Expense>> GetAllByUserAsync(int userId, CancellationToken ct = default);
    Task<Expense?> GetByIdAsync(int id, int userId, CancellationToken ct = default);
    Task AddAsync(Expense expense, CancellationToken ct = default);
    void Remove(Expense expense);
    Task SaveChangesAsync(CancellationToken ct = default);
}