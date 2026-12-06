using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Application.Expenses;

public record ExpenseDto(
    int Id,
    decimal Amount,
    string Description,
    DateOnly Date,
    int CategoryId,
    string CategoryName);

public record ExpenseRequest(
    [Range(0.01, 1_000_000_000)] decimal Amount,
    [Required, StringLength(500, MinimumLength = 1)] string Description,
    DateOnly Date,
    [Range(1, int.MaxValue)] int CategoryId);