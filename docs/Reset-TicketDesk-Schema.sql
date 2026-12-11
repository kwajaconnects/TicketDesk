-- Run this ONCE against the existing database before starting the updated API.
-- The primary keys were migrated from int to Guid, so the old int-based tables
-- cannot be upgraded in place. This drops the old TicketDesk tables so the new
-- InitialCreate migration can recreate them with uniqueidentifier keys.
--
-- WARNING: This deletes all existing TicketDesk data.

USE [AdventureWorks2019];
GO

IF OBJECT_ID(N'TicketDesk.__EFMigrationsHistory', N'U') IS NOT NULL
    DROP TABLE [TicketDesk].[__EFMigrationsHistory];
GO

IF OBJECT_ID(N'TicketDesk.TicketHistories', N'U') IS NOT NULL
    DROP TABLE [TicketDesk].[TicketHistories];
GO

IF OBJECT_ID(N'TicketDesk.Comments', N'U') IS NOT NULL
    DROP TABLE [TicketDesk].[Comments];
GO

IF OBJECT_ID(N'TicketDesk.Tickets', N'U') IS NOT NULL
    DROP TABLE [TicketDesk].[Tickets];
GO

IF OBJECT_ID(N'TicketDesk.Categories', N'U') IS NOT NULL
    DROP TABLE [TicketDesk].[Categories];
GO

IF OBJECT_ID(N'TicketDesk.Users', N'U') IS NOT NULL
    DROP TABLE [TicketDesk].[Users];
GO

-- The API applies the new InitialCreate migration and seeds data on startup.
