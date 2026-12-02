using ExpenseTracker.Domain.Entities;

namespace ExpenseTracker.Application.Categories;

public interface ICategoryRepository
{
    Task<List<Category>> GetAllByUserAsync(int userId, CancellationToken ct = default);
    Task<Category?> GetByIdAsync(int id, int userId, CancellationToken ct = default);
    Task<bool> NameExistsAsync(int userId, string name, int? excludeId, CancellationToken ct = default);
    Task<bool> HasExpensesAsync(int categoryId, CancellationToken ct = default);
    Task AddAsync(Category category, CancellationToken ct = default);
    void Remove(Category category);
    Task SaveChangesAsync(CancellationToken ct = default);
}