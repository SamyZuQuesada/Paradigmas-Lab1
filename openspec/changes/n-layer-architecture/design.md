## Context

Ver `proposal.md` — Why. Estado actual: un único proyecto Web API (`HackerRank1`) con `Controllers → Services → DbContext` en el mismo proyecto y namespaces mezclados (`HackerRank1.*` y `LibraryService.WebAPI.*`). Las entidades `Book`/`Library` viven dentro de `Data/LibraryContext.cs`, los servicios hacen acceso a datos directo, y `Migrations/` está en el proyecto web. El comportamiento externo (endpoints, códigos HTTP, modelo de datos, auth JWT `admin/1234`) debe mantenerse **idéntico**.

## Goals / Non-Goals

**Goals:**
- Solución con proyectos separados por capas: Presentación (Web API), Aplicación (BLL), Infraestructura (DAL/DB), Dominio (entidades).
- Aislar el acceso a datos de los servicios mediante un patrón Repository en la capa de infraestructura.
- Namespaces alineados con cada proyecto; direcciones de dependencia estrictas de capa superior a inferior.
- El proyecto de tests `LibraryService.Integration.Test` sigue compilando y corriendo sobre la nueva estructura.

**Non-Goals:**
- No implementar métodos pendientes (`POST/PUT/DELETE` de libros, `DELETE` de librerías): siguen `NotImplementedException`.
- No cambiar auth (usuario hardcodeado, `TokenGenerator`), CORS, Swagger, EF/Npgsql, ni el modelo de datos.
- No modificar `IntegrationTest/` (net6, fuera del sln).
- No introducir Clean/Onion Architecture, MediatR, CQRS, ni patrones no pedidos.

## Decisions

### 1. Proyectos de la solución

```
Paradigmas-Lab1.sln
├── LibraryService.Domain          (class library) - entidades, interfaces de repositorios
├── LibraryService.Application     (class library) - DTOs, interfaces e implementaciones de servicios (BLL)
├── LibraryService.Infrastructure  (class library) - DbContext, repositorios (EF Core), Migrations
└── LibraryService.WebApi          (renamed de HackerRank1) - Controladores, Startup, Helpers
```

- **Decisión**: separar en proyectos, no en carpetas del mismo proyecto (elección del usuario: "Múltiples proyectos").
- **Alternativas descartadas**: Clean Architecture (más estructura de carpetas de la necesaria para el alcance); un solo proyecto con carpetas (rechazada por el usuario).

### 2. Dependencias entre proyectos (dirección estricta)

```
WebApi ──▶ Application ──┐
   │            │        │
   │            └─────▶ Domain
WebApi ──▶ Infrastructure ──▶ Domain
Infrastructure ──▶ Application   (implementa/consume sus interfaces donde aplique)
```

- Las capas superiores referencian a las inferiores; nunca al revés.
- `Domain` no referencia nada.

### 3. Ubicación de cada tipo

| Tipo actual | Nueva ubicación |
|---|---|
| `Data/LibraryContext.cs` → `LibraryContext` | `LibraryService.Infrastructure` (`Persistence/LibraryContext.cs`) |
| `Book`, `Library` (entidades) | `LibraryService.Domain` → `LibraryService.Domain.Entities` |
| `Entities/JwtSettings.cs` | `LibraryService.Domain.Entities.JwtSettings` |
| `DTO/User.cs`, `LibraryForm.cs`, `BookForm.cs` | `LibraryService.Application.DTO` |
| `Services/*Service` (interfaces e impl) | Interfaces y DTOs en `Application`; implementaciones en `Application` (BLL) que delegan en repositorios |
| `Migrations/*` | `LibraryService.Infrastructure` (`Persistence/Migrations`) junto al DbContext |
| `Controllers/*` | `LibraryService.WebApi` (`Controllers/`) |
| `Helpers/TokenGenerator.cs` | `LibraryService.WebApi` (`Helpers/`) |
| `Startup.cs`, `Program.cs` | `LibraryService.WebApi` (raíz) |

### 4. Repository Pattern en la capa de datos

- Interfaces en `Domain/Repositories/`: `ILibraryRepository`, `IBookRepository` (repos específicos, no genéricos — más simples y conservan la semántica actual).
- Implementaciones en `Infrastructure/Repositories` que encapsulan las queries actuales del `DbContext` (p. ej. `GetByIds(int[])` → `Where(ids.Contains(Id))`, `Get(libraryId, ids)`, etc.).
- `LibrariesService`/`BooksService` (Application) ahora dependen de las interfaces de repositorio, no del `DbContext`, preservando los mismos métodos públicos y resultados.

### 5. Composición de dependencias (Composition Root en Startup)

- En `Startup.ConfigureServices` del WebApi se registran: `DbContextPool`, repositorios, servicios, JWT settings, auth Bearer, CORS y Swagger — igual que hoy, con las referencias actualizadas a los nuevos proyectos.
- Lifetime se mantiene como hoy (`AddTransient` para servicios de datos, `AddScoped` para auth).

### 6. Namespaces y renombrado

- Todo el código pasa a `LibraryService.{Domain|Application|Infrastructure|WebApi}`.
- El proyecto Web API se renombra de `HackerRank1` → `LibraryService.WebApi` (csproj y sln).
- Los tests (`LibraryService.Integration.Test`) actualizan usings y referencias; `Program`/`Startup` (hoy en namespace `LibraryService.WebAPI`) pasan a `LibraryService.WebApi`.

## Risks / Trade-offs

- **[Cambio de namespaces rompe tests]** → Actualizar usings del test; validar con `dotnet build` y `dotnet test` al final.
- **[Refactor de servicios + repositorios pierde comportamiento]** → Los repositorios replican exactamente la lógica de query actual; métodos públicos, firmas y resultados no cambian.
- **[Migraciones EF en otro proyecto]** → Las migraciones dependen de la ubicación del `DbContext` y del provider; al moverlas juntas al proyecto `Infrastructure`, `db.Database.Migrate()` sigue aplicándolas igual (no hay nueva migración).
- **[AddDbContextPool + AddTransient]** → Mantener el mismo combo que hoy; no cambiar lifetimes para no alterar comportamiento.
- **[Rollback]** → Refactor estructural: se revierte con `git revert`/restaurar el sln; los datos (Postgres/Supabase) no se tocan.

## Migration Plan

1. Crear los 3 proyectos class library (Domain, Application, Infrastructure) y renombrar `HackerRank1` → `LibraryService.WebApi` en el sln.
2. Mover y renombrar namespaces de entidades, DTOs, servicios, DbContext, repositorios, Migraciones, Controllers y Helpers (sin cambiar lógica).
3. Reescribir `Startup.cs` con las nuevas referencias y registros del DI.
4. Ajustar `LibraryService.Integration.Test` (usings y referencia a `Program`).
5. `dotnet build` → `dotnet test` (se espera el mismo resultado que hoy: fallan solo los endpoints no implementados).