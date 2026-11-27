using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Application.Categories;

public record CategoryDto(int Id, string Name);

public record CategoryRequest(
    [property: Required, StringLength(100, MinimumLength = 1)] string Name);