using Microsoft.EntityFrameworkCore;
using TicketDesk.Domain.Entities;

namespace TicketDesk.Application.Data;

/// <summary>
/// Exposes the EF Core entity sets plus one unit-of-work commit operation to application services.
/// </summary>
public interface IAppDbContext
{
    /// <summary>User accounts, including their roles and activation state.</summary>
    DbSet<User> Users { get; }
    /// <summary>Tickets with their current status, priority and assignment.</summary>
    DbSet<Ticket> Tickets { get; }
    /// <summary>Categories used to classify tickets.</summary>
    DbSet<Category> Categories { get; }
    /// <summary>Audit records of ticket status transitions.</summary>
    DbSet<TicketHistory> TicketHistories { get; }
    /// <summary>Commits all pending tracked changes as a single unit of work.</summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
