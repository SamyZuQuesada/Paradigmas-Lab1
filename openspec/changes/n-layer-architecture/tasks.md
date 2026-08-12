## 1. Proyectos y estructura de la solución

- [ ] 1.1 Crear los proyectos class library `LibraryService.Domain`, `LibraryService.Application` y `LibraryService.Infrastructure` (`dotnet new classlib`) en la raíz de la solución.
- [ ] 1.2 Renombrar el proyecto Web API de `HackerRank1` a `LibraryService.WebApi` (csproj, carpeta y entrada del sln).
- [ ] 1.3 Agregar la referencia de proyecto de `LibraryService.WebApi` → Application e Infrastructure, e Infrastructure → Application (genera la cadena WebApi → Application → Infra → Domain con referencias correctas).
- [ ] 1.4 Repartir los paquetes NuGet entre los proyectos según usos: EF Core + Npgsql + Design en Infrastructure; Newtonsoft en Application; JWT/Swagger en WebApi (eliminar del proyecto de origen).

## 2. Capa de Dominio

- [ ] 2.1 Mover `Book` y `Library` desde `Data/LibraryContext.cs` a `LibraryService.Domain.Entities`, manteniendo propiedades y DataAnnotations idénticas.
- [ ] 2.2 Mover `JwtSettings` a `LibraryService.Domain.Entities`.
- [ ] 2.3 Crear interfaces `ILibraryRepository` y `IBookRepository` en `LibraryService.Domain.Repositories` con los métodos que hoy exponen los servicios (Get por ids, Get por libraryId, Add, AddRange, Update, Delete).

## 3. Capa de Aplicación

- [ ] 3.1 Mover `User`, `BookForm` y `LibraryForm` a `LibraryService.Application.DTOs` (revisar atributos JsonProperty de NewtonsoftJson).
- [ ] 3.2 Mover las interfaces `ILibrariesService`, `IBooksService` e `AuthenticationService` (y la interfaz de auth) a `LibraryService.Application.Services`, con DTOs de dominio no directos.
- [ ] 3.3 Reescribir `LibrariesService` y `BooksService` para depender de las interfaces de repositorio (Domain) en lugar del `DbContext`, conservando firmas y resultados idénticos (incluidos los `NotImplementedException` actuales).
- [ ] 3.4 Mantener `AuthenticationService` (usuario `admin/1234 hardcodeado) en la capa de Aplicación sin cambios de comportamiento.

## 4. Capa de Infraestructura

- [ ] 4.1 Mover `LibraryContext` a `LibraryService.Infrastructure.Persistence` y agregar los `DbSet` de Books/Libraries.
- [ ] 4.2 Implementar `LibraryRepository` y `BookRepository` en `LibraryService.Infrastructure.Repositories` encapsulando las queries actuales (por ids, por libraryId, etc.) sobre el DbContext.
- [ ] 4.3 Mover las migraciones existentes junto al DbContext a `LibraryService.Infrastructure.Persistence.Migrations` (mismo nombre del `MigrationsAssembly`) sin crear nuevas.
- [ ] 4.4 Verificar que `db.Database.Migrate()` en el arranque sigue aplicando la migración existente (no debe crearse migración nueva).

## 5. Capa de Presentación (WebApi)

- [ ] 5.1 Mover `AuthController`, `BooksController` y `LibrariesController` a `LibraryService.WebApi.Controllers` con namespaces actualizados y sin cambiar rutas ni atributos (`ApiController`, `Route`, `HttpX`).
- [ ] 5.2 Mover `TokenGenerator` a `LibraryService.WebApi.Helpers`.
- [ ] 5.3 Mover y reescribir `Startup.cs`/`Program.cs` para registrar con nuevas refs: JwtSettings, DbContextPool (Npgsql, retry), repositorios, servicios, auth Bearer, CORS (Frontend), Swagger y Migrate en `Configure`.
- [ ] 5.4 Eliminar el proyecto antiguo (`HackerRank1`) una vez todo movido y compilado.

## 6. Tests de integración

- [ ] 6.1 Actualizar usings y referencias en `LibraryService.Integration.Test` a las nuevas namespaces de `LibraryService.Domain/.Application` (Book, Library, BookForm, Program/Startup).
- [ ] 6.2 Corregir que el `WebApplicationFactory<Program>` apunte al tipo correcto del nuevo proyecto WebApi.

## 7. Verificación

- [ ] 7.1 `dotnet build` de toda la solución sin errores ni warnings nuevos.
- [ ] 7.2 `dotnet test` en `LibraryService.Integration.Test`: validar que siguen fallando los tests del `TestAddBook`/`TestGetBooks`/`TestDeleteBook` **exclusivamente** por el `NotImplementedException` de los métodos pendientes (mismo comportamiento que antes de la migración).
- [ ] 7.3 Confirmar que no quedan archivos huérfanos en `HackerRank1` ni referencias a los namespaces viejos (`LibraryService.WebAPI.Data` internos).