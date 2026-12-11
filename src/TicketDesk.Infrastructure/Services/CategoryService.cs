using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TicketDesk.Application.Data;
using TicketDesk.Application.DTOs;
using TicketDesk.Application.Interfaces;
using TicketDesk.Domain.Entities;

namespace TicketDesk.Infrastructure.Services;

/// <summary>
/// Manages ticket categories, including soft deletion of categories still referenced by tickets.
/// </summary>
public class CategoryService : ICategoryService
{
    private readonly IAppDbContext _context;
    private readonly ILogger<CategoryService> _logger;

    /// <summary>
    /// Creates a category service with data and logging dependencies.
    /// </summary>
    public CategoryService(IAppDbContext context, ILogger<CategoryService> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Lists all active categories ordered by name.
    /// </summary>
    public async Task<List<CategoryDto>> GetAllAsync()
    {
        return await _context.Categories
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .Select(c => new CategoryDto(c.Id, c.Name, c.Description))
            .ToListAsync();
    }

    /// <summary>
    /// Returns an active category by id, or null when it does not exist or was deactivated.
    /// </summary>
    public async Task<CategoryDto?> GetByIdAsync(Guid id)
    {
        var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id && c.IsActive);
        return category == null ? null : MapToDto(category);
    }

    /// <summary>
    /// Creates a new active category and returns its DTO.
    /// </summary>
    public async Task<CategoryDto> CreateAsync(CreateCategoryRequest request)
    {
        var category = new Category(request.Name, request.Description);
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Category {CategoryId} created", category.Id);
        return MapToDto(category);
    }

    /// <summary>
    /// Updates an active category, or returns null if no such category exists.
    /// </summary>
    public async Task<CategoryDto?> UpdateAsync(Guid id, UpdateCategoryRequest request)
    {
        var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id && c.IsActive);
        if (category == null) return null;

        category.Update(request.Name, request.Description);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Category {CategoryId} updated", id);
        return MapToDto(category);
    }

    /// <summary>
    /// Deactivates a category instead of deleting it, preserving ticket references.
    /// </summary>
    public async Task<bool> DeleteAsync(Guid id)
    {
        var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id && c.IsActive);
        if (category == null) return false;

        // Soft delete: tickets still reference this category.
        category.SetActive(false);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Category {CategoryId} deactivated", id);
        return true;
    }

    private static CategoryDto MapToDto(Category c) => new(c.Id, c.Name, c.Description);
}
