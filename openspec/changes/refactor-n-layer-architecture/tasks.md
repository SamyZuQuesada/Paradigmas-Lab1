## 1. Domain Layer Refactoring

- [ ] 1.1 Create `ILibraryRepository.cs` and `IBookRepository.cs` interfaces in `LibraryService.Domain/Interfaces/`.
- [ ] 1.2 Verify `Book.cs`, `Library.cs`, `User.cs`, and `JwtSettings.cs` in `LibraryService.Domain/Entities/` remain framework-independent.

## 2. Infrastructure Layer & Repository Pattern

- [ ] 2.1 Create `LibraryRepository.cs` implementing `ILibraryRepository` using `LibraryContext` in `LibraryService.Infrastructure/Repositories/`.
- [ ] 2.2 Create `BookRepository.cs` implementing `IBookRepository` using `LibraryContext` in `LibraryService.Infrastructure/Repositories/`.
- [ ] 2.3 Verify EF Core migration preservation strategy (`20260528004745_InitialCreate.cs`).

## 3. Application Layer & DTO Mapping

- [ ] 3.1 Define DTO models (`LibraryDto`, `CreateLibraryDto`, `UpdateLibraryDto`, `BookDto`, `CreateBookDto`, `UpdateBookDto`) in `LibraryService.Application/DTOs/`.
- [ ] 3.2 Implement manual mapping extension methods (`LibraryMappingExtensions.cs`, `BookMappingExtensions.cs`) in `LibraryService.Application/Mappers/`.
- [ ] 3.3 Refactor `LibrariesService.cs` and `BooksService.cs` to depend on `ILibraryRepository` and `IBookRepository` instead of `LibraryContext`.

## 4. Presentation Layer Controllers & Dependency Injection

- [ ] 4.1 Update `LibrariesController.cs` to accept/return DTOs (`LibraryDto`, `CreateLibraryDto`) and handle `NotFound()` properly.
- [ ] 4.2 Update `BooksController.cs` to accept/return DTOs (`BookDto`, `CreateBookDto`) and handle `NotFound()` properly.
- [ ] 4.3 Update `Startup.cs` to register `ILibraryRepository` and `IBookRepository` in the Dependency Injection container.

## 5. Verification & Testing

- [ ] 5.1 Run `dotnet build` on the solution to verify zero errors and zero warnings.
- [ ] 5.2 Test Swagger UI endpoints to verify API contracts and DTO schemas.
