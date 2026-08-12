## Why

Refactor the existing monolithic `LibraryService` Web API into a clean N-Layer Architecture (Presentation, Application, Domain, Infrastructure with Repository Pattern and DTO Mapping) to improve separation of concerns, maintainability, testability, and adherence to enterprise .NET standards while strictly preserving all existing functionality and Supabase database schemas.

## What Changes

- **Domain Layer**: Contains `Book`, `Library`, `User`, `JwtSettings` entities, and Domain Repository Interfaces (`ILibraryRepository`, `IBookRepository`). Independent from EF Core and ASP.NET Core.
- **Infrastructure Layer**: Contains `LibraryContext`, EF Core configurations, PostgreSQL/Supabase integration, existing migrations (`20260528004745_InitialCreate`), and concrete repository implementations (`LibraryRepository`, `BookRepository`).
- **Application Layer**: Contains Service Interfaces (`ILibrariesService`, `IBooksService`, `IAuthenticationService`), Service Implementations (`LibrariesService`, `BooksService`, `AuthenticationService`), DTO models (`BookDto`, `LibraryDto`, `CreateBookDto`, `UpdateBookDto`, `CreateLibraryDto`, `UpdateLibraryDto`), DTO Mappers (manual mapping methods), and `TokenGenerator`. Services depend strictly on `ILibraryRepository` and `IBookRepository` instead of `LibraryContext`.
- **Presentation Layer**: Controllers (`AuthController`, `BooksController`, `LibrariesController`) handle HTTP contracts, validate input, call Application Services, and return HTTP responses using DTOs without exposing persistence entities.
- **Dependency Injection & Inward Flow**: All dependencies point inward toward Application and Domain abstractions.

## Capabilities

### New Capabilities
- `library-service`: Layered architecture implementation with Repository pattern, manual DTO mapping, and migration preservation strategy.

### Modified Capabilities

## Impact
- **Affected Projects**: `LibraryService.Domain`, `LibraryService.Infrastructure`, `LibraryService.Application`, `LibraryService.Api`.
- **API Contracts**: Preserved 100% (HTTP verbs, paths `/login`, `/api/libraries`, `/api/libraries/{libraryId}/books`).
- **Database Schema**: Preserved 100% (PostgreSQL tables `Libraries` and `Books` on Supabase remain unchanged).
