using ExpenseTracker.Application.Common.Exceptions;
using ExpenseTracker.Application.Common.Interfaces;
using ExpenseTracker.Domain.Entities;

namespace ExpenseTracker.Application.Categories;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categories;
    private readonly ICurrentUser _currentUser;

    public CategoryService(ICategoryRepository categories, ICurrentUser currentUser)
    {
        _categories = categories;
        _currentUser = currentUser;
    }

    public async Task<List<CategoryDto>> GetAllAsync(CancellationToken ct = default)
    {
        var items = await _categories.GetAllByUserAsync(_currentUser.UserId, ct);
        return items.Select(ToDto).ToList();
    }

    public async Task<CategoryDto> GetByIdAsync(int id, CancellationToken ct = default)
        => ToDto(await GetOwnedAsync(id, ct));

    public async Task<CategoryDto> CreateAsync(CategoryRequest request, CancellationToken ct = default)
    {
        var userId = _currentUser.UserId;
        var name = request.Name.Trim();

        if (await _categories.NameExistsAsync(userId, name, null, ct))
            throw new ConflictException($"Category '{name}' already exists.");

        var category = new Category { Name = name, UserId = userId };
        await _categories.AddAsync(category, ct);
        await _categories.SaveChangesAsync(ct);

        return ToDto(category);
    }

    public async Task UpdateAsync(int id, CategoryRequest request, CancellationToken ct = default)
    {
        var category = await GetOwnedAsync(id, ct);
        var name = request.Name.Trim();

        if (await _categories.NameExistsAsync(category.UserId, name, category.Id, ct))
            throw new ConflictException($"Category '{name}' already exists.");

        category.Name = name;
        await _categories.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var category = await GetOwnedAsync(id, ct);

        if (await _categories.HasExpensesAsync(category.Id, ct))
            throw new ConflictException("Category has expenses and cannot be deleted.");

        _categories.Remove(category);
        await _categories.SaveChangesAsync(ct);
    }

    private async Task<Category> GetOwnedAsync(int id, CancellationToken ct)
        => await _categories.GetByIdAsync(id, _currentUser.UserId, ct)
           ?? throw new NotFoundException($"Category {id} was not found.");

    private static CategoryDto ToDto(Category c) => new(c.Id, c.Name);
}