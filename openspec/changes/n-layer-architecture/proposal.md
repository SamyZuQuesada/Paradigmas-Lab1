## Why

El proyecto actual (`HackerRank1.sln`) es un único proyecto Web API donde los controladores llaman servicios que acceden directo al `DbContext` (EF Core): entidades definidas dentro de `Data/LibraryContext.cs`, servicios que mezclan reglas de negocio con queries de datos, y namespaces mezclados (`HackerRank1.*` vs `LibraryService.WebAPI.*`). Esta estructura monolítica impide probar por capas, dificulta el mantenimiento y no sigue las arquitecturas N-Layer usadas en .NET. Se propone reorganizar la solución en capas (Presentación → Aplicación → Infraestructura → Dominio), cada una en su propio proyecto.

## What Changes

Refactor estructural: **no cambia comportamiento externo** (endpoints, rutas, códigos HTTP, modelo de datos y auth JWT quedan idénticos).

- Crear proyectos class library: `LibraryService.Domain` (entidades, interfaces de repositorios), `LibraryService.Application` (DTOs, servicios BLL), `LibraryService.Infrastructure` (DbContext, repositorios EF Core, Migraciones).
- Renombrar `HackerRank1` → `LibraryService.WebApi` (presentación: Controladores, Startup, Helpers).
- Introducir Repository Pattern: los servicios BLL dejan de tocar el `DbContext` y dependen de interfaces de repositorio.
- Ajustar namespaces a `LibraryService.{Domain|Application|Infrastructure|WebApi}`.
- Actualizar `LibraryService.Integration.Test` (usings y referencias) para que siga compilando.
- Mover `Migrations/` junto al `DbContext` al proyecto de Infraestructura (la migración existente se aplica igual vía `db.Database.Migrate()`).
- **BREAKING** (interno): cambian namespaces, nombres de proyectos y referencias del sln; el contrato HTTP y el modelo de datos no cambian.

## Capabilities

### New Capabilities

Ninguno. Se trata de un **refactor puro** que no altera el comportamiento observable del sistema; por eso el cambio declara `skip_specs: true` en `.openspec.yaml`.

### Modified Capabilities

Ninguna (no hay specs existentes en `openspec/specs/`).

## Impact

- **Código**: reorganización de archivos entre 4 proyectos; cambios de namespaces y referencias de proyecto.
- **API externa**: sin cambios (rutas, métodos, códigos de respuesta).
- **Tests**: `LibraryService.Integration.Test` debe ajustar usings; `IntegrationTest/` (net6) queda fuera del sln y del alcance.
- **Datos**: sin nuevas migraciones; PostgreSQL (Supabase) y modelo de datos intactos.
- **Dependencias**: paquetes (EF Core, JWT, Swagger, Npgsql, Newtonsoft) se reparten entre los proyectos según los use cada capa.