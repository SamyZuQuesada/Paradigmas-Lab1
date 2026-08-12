## Context

The current `LibraryService` project was structured into folders inside a single Web API project. While logic was somewhat separated into services and controllers, the services directly referenced `LibraryContext` (violating Repository Pattern), controllers directly accepted and exposed Entity models (`Library`, `Book`), and DTO mapping was incomplete.

## Goals / Non-Goals

**Goals:**
- Implement Repository Pattern: Define `ILibraryRepository` and `IBookRepository` in Domain, and implement them in Infrastructure.
- Update Services (`LibrariesService`, `BooksService`) in Application to depend exclusively on `ILibraryRepository` and `IBookRepository`.
- Implement DTOs & Manual Mappers: Define `LibraryDto`, `CreateLibraryDto`, `UpdateLibraryDto`, `BookDto`, `CreateBookDto`, `UpdateBookDto` in Application layer, with explicit static/manual extension mappers (`LibraryMappingExtensions`, `BookMappingExtensions`).
- Update Controllers (`LibrariesController`, `BooksController`) to strictly accept/return DTOs and handle Not Found responses appropriately.
- Maintain Migration Preservation: Retain `20260528004745_InitialCreate` with identical table schemas for Supabase PostgreSQL.

**Non-Goals:**
- Introducing heavy third-party mapping libraries like AutoMapper (manual extension mappers fulfill requirements cleanly without overhead).
- Changing existing route paths (`/login`, `/api/libraries`, `/api/libraries/{libraryId}/books`).

## Decisions

### 1. Repository Pattern Isolation
- **Decision**: Define `ILibraryRepository` and `IBookRepository` interfaces in `Domain/Interfaces/`. Implement `LibraryRepository` and `BookRepository` in `Infrastructure/Repositories/`.
- **Rationale**: Decouples EF Core DbContext queries from Application business logic.
- **Alternatives Considered**: Direct DbContext usage in Application Services (Rejected due to prompt constraint requiring Repository pattern).

### 2. Manual DTO Extension Mapping
- **Decision**: Create `LibraryMappingExtensions.cs` and `BookMappingExtensions.cs` in `Application/Mappers/` with methods like `ToDto()`, `ToEntity()`.
- **Rationale**: Zero external library overhead, transparent, easy to test, and avoids unexpected reflection runtime issues.
- **Alternatives Considered**: AutoMapper / Mapster (Rejected per prompt constraint "Add mapping manually without introducing an unnecessary mapping library").

### 3. Migration Preservation Strategy
- **Decision**: Keep migration name `20260528004745_InitialCreate` and snapshot intact in `Infrastructure/Migrations/`.
- **Rationale**: Ensures Supabase PostgreSQL tables (`Libraries`, `Books`) match existing DB state without table drop/recreate risks.

## Risks / Trade-offs

- [Risk] Database connection failure on Supabase → Mitigation: Retain retry policies on PostgreSQL connection strings in `Startup.cs`.
- [Risk] Mismatched DTO fields → Mitigation: Manual extension methods with compile-time type safety.
