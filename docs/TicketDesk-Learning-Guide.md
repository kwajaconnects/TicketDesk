# 🎟️ TicketDesk – Learning Guide & Context

This document is the **learning context** for the TicketDesk project and lists the topics you need to learn and go through.

---

# C# / .NET / ASP.NET Core

## Overview
Backend is written in **C#** on **.NET 10 (`net10.0`)** with **ASP.NET Core**.

## C# Fundamentals
- OOP, interfaces, DI, async/await, LINQ, records, generics, nullable

## .NET & ASP.NET Core Basics
- `WebApplication`, DI, middleware, controllers, routing, config

---

# Clean Architecture

## Overview
...

## Layers
- Domain
- Application
- Infrastructure
- API

## Dependency Rules
- Dependencies point inward only.

## Mapping to TicketDesk
- Domain → Entities, enums, guards
- Application → DTOs, interfaces, MediatR contracts
- Infrastructure → EF Core, handlers
- API → Controllers, JWT

---

# EF Core

## Overview
...

## DbContext & DbSet
...

## Model Building with OnModelCreating / ModelBuilder
...

## Migrations & Database
...

## Queries & SaveChanges
...

---

# MediatR

## Overview
...

## Core Concepts
- `IRequest`, `IRequest<T>`, `IRequestHandler`, `IMediator`, `Send`

## Usage in TicketDesk
- Queries / Commands / Handlers

---

# JWT Authentication

## Overview
...

## Backend
...

---

# REST API

## Overview
...

## Fundamentals
- HTTP verbs, status codes, DTOs, controllers

## TicketDesk Endpoints
- Auth, Tickets, Categories, Agents

---

# CQRS

## Overview

## Queries vs Commands

## TicketDesk Example

---

# Event Sourcing

## Overview

## Concepts

## Where It Fits TicketDesk

---

# Entity Framework Tracking

## Overview

## Change Tracking

---

# DTOs

## Overview

## Purpose

---

# .NET / .NET 10 / ASP.NET Core

## Versions & Frameworks
- `net10.0`

---

# 📚 Learning Guide – Topics to Learn & Go Through

1. **Clean Architecture** — Layers, Dependency Rules, Mapping
2. **EF Core** — DbContext, Model Building, Migrations, Queries, Tracking, SaveChanges
3. **MediatR** — IRequest, IRequestHandler, IMediator, Send, Handlers
4. **C# / .NET / ASP.NET Core** — Fundamentals, async/await, DI, controllers
5. **JWT Authentication** — Claims, Bearer, token validation
6. **REST API** — Verbs, Status Codes, DTOs, Controllers, Error Handling
7. **CQRS** — Queries vs Commands
8. **Event Sourcing** — Events, Streams, Append-only
9. **Entity Framework Tracking** — Change Tracking, States, SaveChanges
10. **DTOs** — Purpose & Usage
11. **.NET / .NET 10 / ASP.NET Core** — Framework Versions

## Suggested Learning Order

1. C# + .NET + ASP.NET Core fundamentals
2. REST API + JWT
3. EF Core
4. Clean Architecture
5. MediatR + CQRS
6. Event Sourcing (advanced)

---

# 🔍 Recommended Search / Study Keywords

- Clean Architecture .NET
- EF Core OnModelCreating
- MediatR IRequestHandler
- JWT Bearer ASP.NET Core
- REST API status codes
- CQRS vs CRUD
- Event Sourcing
- EF Core change tracking
- DTO pattern
- .NET 10 clean architecture
