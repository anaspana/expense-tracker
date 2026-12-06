using ExpenseTracker.Application.Expenses;
using ExpenseTracker.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Infrastructure.Persistence.Repositories;

public class ExpenseRepository : IExpenseRepository
{
    private readonly AppDbContext _db;

    public ExpenseRepository(AppDbContext db) => _db = db;

    public Task<List<Expense>> GetAllByUserAsync(int userId, CancellationToken ct = default)
        => _db.Expenses
              .AsNoTracking()
              .Include(e => e.Category)
              .Where(e => e.UserId == userId)
              .OrderByDescending(e => e.Date)
              .ThenByDescending(e => e.Id)
              .ToListAsync(ct);

    public Task<Expense?> GetByIdAsync(int id, int userId, CancellationToken ct = default)
        => _db.Expenses
              .Include(e => e.Category)
              .FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId, ct);

    public async Task AddAsync(Expense expense, CancellationToken ct = default)
        => await _db.Expenses.AddAsync(expense, ct);

    public void Remove(Expense expense) => _db.Expenses.Remove(expense);

    public async Task SaveChangesAsync(CancellationToken ct = default)
        => await _db.SaveChangesAsync(ct);
}