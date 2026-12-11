using Microsoft.EntityFrameworkCore;

using TicketDesk.Application.Data;
using TicketDesk.Domain.Entities;

namespace TicketDesk.Infrastructure.Data;

/// <summary>
/// Populates the database with the default set of ticket categories.
/// </summary>
public static class SeedData
{
    /// <summary>
    /// Seeds default categories once, leaving any existing data untouched.
    /// </summary>
    public static async Task SeedAsync(IAppDbContext context)
    {
        // Any existing category means the database has already been seeded; avoid duplicating data.
        if (await context.Categories.AnyAsync()) return;

        var categories = new List<Category>
        {
            new("Technical Support", "Hardware, software, and network issues"),
            new("Billing", "Invoice and payment related questions"),
            new("Feature Request", "New feature suggestions"),
            new("General Inquiry", "General questions and feedback"),
        };
        context.Categories.AddRange(categories);

        

        await context.SaveChangesAsync(CancellationToken.None);
    }
}
