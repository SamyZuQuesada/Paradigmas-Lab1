## Purpose

Provides a clean N-Layer RESTful web service API for managing library entities, book collections, and authentication using Repository and DTO patterns.

## ADDED Requirements

### Requirement: Layered Architecture and Dependency Injection
The system SHALL organize code into Presentation, Application, Domain, and Infrastructure layers using Repository Pattern and Dependency Injection.

#### Scenario: Inward Dependency Resolution
- **WHEN** the application starts up and handles requests
- **THEN** controllers depend on Application Service interfaces, services depend on Domain Repository interfaces, and infrastructure implements data persistence without exposing EF Core models directly to presentation controllers.

### Requirement: DTO Mapping for Controllers
The system SHALL use Data Transfer Objects (DTOs) for input parameters and response outputs in all controller endpoints.

#### Scenario: Controller receives DTO and returns DTO
- **WHEN** a client posts a Library or Book creation request to the API
- **THEN** the controller receives a DTO, delegates to the application service, and returns a DTO without leaking EF Core persistence entities.

### Requirement: Database Schema and Migration Preservation
The system SHALL preserve existing database tables (`Libraries` and `Books`) and EF Core migration history when connecting to Supabase PostgreSQL.

#### Scenario: Startup schema validation
- **WHEN** the Web API application starts up and connects to Supabase
- **THEN** the existing database tables are preserved and migrated without recreating, renaming, or dropping existing tables.
