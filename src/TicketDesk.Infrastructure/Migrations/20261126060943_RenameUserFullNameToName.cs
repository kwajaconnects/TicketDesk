using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TicketDesk.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RenameUserFullNameToName : Migration
    {
        /// <inheritdoc />
        // This database is shared with other projects. A different migration
        // (20261126060102_RenameUserFullNameToName) may already have renamed the
        // column, so a plain RenameColumn would fail with "parameter @objname is
        // ambiguous" on startup. Guard it so applying this migration is idempotent.
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF COL_LENGTH(N'TicketDesk.Users', N'FullName') IS NOT NULL
                   AND COL_LENGTH(N'TicketDesk.Users', N'Name') IS NULL
                BEGIN
                    EXEC sp_rename N'[TicketDesk].[Users].[FullName]', N'Name', 'COLUMN';
                END
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF COL_LENGTH(N'TicketDesk.Users', N'Name') IS NOT NULL
                   AND COL_LENGTH(N'TicketDesk.Users', N'FullName') IS NULL
                BEGIN
                    EXEC sp_rename N'[TicketDesk].[Users].[Name]', N'FullName', 'COLUMN';
                END
                """);
        }
    }
}
