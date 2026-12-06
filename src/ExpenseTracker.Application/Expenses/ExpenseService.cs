using ExpenseTracker.Application.Categories;
using ExpenseTracker.Application.Common.Exceptions;
using ExpenseTracker.Application.Common.Interfaces;
using ExpenseTracker.Domain.Entities;

namespace ExpenseTracker.Application.Expenses;

public class ExpenseService : IExpenseService
{
    private readonly IExpenseRepository _expenses;
    private readonly ICategoryRepository _categories;
    private readonly ICurrentUser _currentUser;

    public ExpenseService(
        IExpenseRepository expenses,
        ICategoryRepository categories,
        ICurrentUser currentUser)
    {
        _expenses = expenses;
        _categories = categories;
        _currentUser = currentUser;
    }

    public async Task<List<ExpenseDto>> GetAllAsync(CancellationToken ct = default)
    {
        var items = await _expenses.GetAllByUserAsync(_currentUser.UserId, ct);
        return items.Select(ToDto).ToList();
    }

    public async Task<ExpenseDto> GetByIdAsync(int id, CancellationToken ct = default)
        => ToDto(await GetOwnedAsync(id, ct));

    public async Task<ExpenseDto> CreateAsync(ExpenseRequest request, CancellationToken ct = default)
    {
        ValidateRequest(request);
        var userId = _currentUser.UserId;
        var category = await GetOwnedCategoryAsync(request.CategoryId, userId, ct);

        var expense = new Expense
        {
            Amount = request.Amount,
            Description = request.Description.Trim(),
            Date = request.Date,
            UserId = userId,
            CategoryId = category.Id,
            Category = category
        };

        await _expenses.AddAsync(expense, ct);
        await _expenses.SaveChangesAsync(ct);

        return ToDto(expense);
    }

    public async Task UpdateAsync(int id, ExpenseRequest request, CancellationToken ct = default)
    {
        ValidateRequest(request);
        var expense = await GetOwnedAsync(id, ct);
        var category = await GetOwnedCategoryAsync(request.CategoryId, expense.UserId, ct);

        expense.Amount = request.Amount;
        expense.Description = request.Description.Trim();
        expense.Date = request.Date;
        expense.CategoryId = category.Id;

        await _expenses.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var expense = await GetOwnedAsync(id, ct);
        _expenses.Remove(expense);
        await _expenses.SaveChangesAsync(ct);
    }

    private async Task<Expense> GetOwnedAsync(int id, CancellationToken ct)
        => await _expenses.GetByIdAsync(id, _currentUser.UserId, ct)
           ?? throw new NotFoundException($"Expense {id} was not found.");

    private async Task<Category> GetOwnedCategoryAsync(int categoryId, int userId, CancellationToken ct)
        => await _categories.GetByIdAsync(categoryId, userId, ct)
           ?? throw new BadRequestException($"Category {categoryId} does not exist.");

    private static void ValidateRequest(ExpenseRequest request)
    {
        if (decimal.Round(request.Amount, 2) != request.Amount)
            throw new BadRequestException("Amount must have at most 2 decimal places.");

        if (request.Date == default)
            throw new BadRequestException("Date is required.");
    }

    private static ExpenseDto ToDto(Expense e)
        => new(e.Id, e.Amount, e.Description, e.Date, e.CategoryId, e.Category.Name);
}