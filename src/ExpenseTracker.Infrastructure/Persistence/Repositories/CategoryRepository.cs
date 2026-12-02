using ExpenseTracker.Application.Categories;
using ExpenseTracker.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Infrastructure.Persistence.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _db;

    public CategoryRepository(AppDbContext db) => _db = db;

    public Task<List<Category>> GetAllByUserAsync(int userId, CancellationToken ct = default)
        => _db.Categories
              .AsNoTracking()
              .Where(c => c.UserId == userId)
              .OrderBy(c => c.Name)
              .ToListAsync(ct);

    public Task<Category?> GetByIdAsync(int id, int userId, CancellationToken ct = default)
        => _db.Categories.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId, ct);

    public Task<bool> NameExistsAsync(int userId, string name, int? excludeId, CancellationToken ct = default)
        => _db.Categories.AnyAsync(
               c => c.UserId == userId && c.Name == name && (excludeId == null || c.Id != excludeId), ct);

    public Task<bool> HasExpensesAsync(int categoryId, CancellationToken ct = default)
        => _db.Expenses.AnyAsync(e => e.CategoryId == categoryId, ct);

    public async Task AddAsync(Category category, CancellationToken ct = default)
        => await _db.Categories.AddAsync(category, ct);

    public void Remove(Category category) => _db.Categories.Remove(category);

    public async Task SaveChangesAsync(CancellationToken ct = default)
        => await _db.SaveChangesAsync(ct);
}