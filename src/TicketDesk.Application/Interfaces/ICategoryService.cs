using TicketDesk.Application.DTOs;

namespace TicketDesk.Application.Interfaces;

/// <summary>
/// Read and write operations for the category catalog used to classify tickets.
/// </summary>
public interface ICategoryService
{
    /// <summary>Lists all available categories.</summary>
    Task<List<CategoryDto>> GetAllAsync();

    /// <summary>Finds a category by id, or returns null when it does not exist.</summary>
    Task<CategoryDto?> GetByIdAsync(Guid id);

    /// <summary>Adds a new category.</summary>
    Task<CategoryDto> CreateAsync(CreateCategoryRequest request);

    /// <summary>Edits a category, or returns null when the id is unknown.</summary>
    Task<CategoryDto?> UpdateAsync(Guid id, UpdateCategoryRequest request);

    /// <summary>Removes a category; returns false when the id is unknown.</summary>
    Task<bool> DeleteAsync(Guid id);
}
