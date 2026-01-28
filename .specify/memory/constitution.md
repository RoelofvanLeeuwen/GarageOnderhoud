<!--
SYNC IMPACT REPORT
==================
Version Change: Template → 1.0.0 (Initial constitution for Auto Onderhoud)
Modified Principles: N/A (initial creation)
Added Sections: All core principles, Technical Stack, Definition of Done, Governance
Removed Sections: None

Templates Status:
✅ plan-template.md - Reviewed, aligned with Clean Architecture and .NET 8 structure
✅ spec-template.md - Reviewed, compatible with functional requirements approach
✅ tasks-template.md - Reviewed, compatible with test-first and async patterns

Follow-up TODOs: None - all placeholders resolved

Rationale: MINOR version (1.0.0) - Initial constitution establishment for new project
-->

# Auto Onderhoud Blazor Constitution

## Core Principles

### I. Clean Architecture (NON-NEGOTIABLE)

The application MUST follow Clean Architecture with strict separation of concerns across four projects:

- **Domain**: Contains Entities and Interfaces only - no dependencies on other layers
- **Application**: Contains DTOs, Extensions, Interfaces, and Services - depends only on Domain
- **Infrastructure**: Contains Data (AppDbContext), Repositories - implements Domain and Application interfaces
- **Presentation**: Blazor Web App (Interactive Server, Global render mode) - depends on Application interfaces only

**Rationale**: Ensures testability, maintainability, and clear separation between business logic and infrastructure concerns.

### II. Repository Pattern (MANDATORY)

All data access MUST go through the Repository Pattern:

- Every entity MUST have a corresponding repository interface in Domain
- Repository implementations MUST reside in Infrastructure/Repositories
- Services in Application MUST depend on repository interfaces, never on DbContext directly
- No direct database access from Presentation or Application layers

**Rationale**: Enables unit testing with mocked repositories and maintains data access abstraction.

### III. Entity Base Standard (MANDATORY)

All entities MUST inherit from or implement a base structure with:

- `Guid Id` - Primary key
- `DateTime CreatedDate` - Timestamp of creation
- `DateTime? ModifyDate` - Timestamp of last modification (nullable)
- `DateTime? DeletedDate` - Soft delete timestamp (nullable)

**Rationale**: Ensures consistent auditing, enables soft deletes, and provides uniform entity identification across the application.

### IV. Async-First Development (MANDATORY)

All I/O operations MUST use async/await:

- All repository methods MUST end with `Async` suffix and return `Task<T>` or `Task`
- All service methods MUST end with `Async` suffix and return `Task<T>` or `Task`
- All Blazor event handlers performing I/O MUST be async
- Use `ConfigureAwait(false)` in library code where appropriate

**Rationale**: Ensures scalability and prevents thread blocking in server-side Blazor applications.

### V. Thin UI Layer (NON-NEGOTIABLE)

Blazor components MUST remain presentation-focused:

- NO business logic in .razor files or code-behind
- Components MUST only call service interfaces
- All business rules MUST reside in Application layer services
- Components are responsible ONLY for: rendering, user input collection, service invocation, error display

**Rationale**: Keeps UI testable, maintainable, and prevents business logic duplication across pages.

### VI. Test-First for Core Logic (MANDATORY)

Minimal unit tests MUST be created for:

- All service classes in Application layer
- All repository implementations in Infrastructure layer
- All interfaces with multiple implementations

Tests MUST:

- Use xUnit, NUnit, or MSTest framework
- Mock dependencies using Moq or NSubstitute
- Focus on business logic validation, not trivial getters/setters
- Achieve green status before feature is considered "done"

**Rationale**: Ensures core business logic reliability and enables safe refactoring.

### VII. English Codebase, Dutch Development (MANDATORY)

All source code MUST be in English:

- Class names, method names, variable names, properties: English
- XML documentation comments: English
- Code comments (when necessary): English

Development process MAY use Dutch:

- User stories and specifications: Dutch
- Commit messages: Dutch or English
- Team communication: Dutch

**Rationale**: Ensures codebase accessibility to international developers and follows industry standards.

### VIII. XML Documentation (MANDATORY)

Services, repositories, and public interfaces MUST include XML documentation:

```csharp
/// <summary>
/// Retrieves all maintenance records for the specified vehicle.
/// </summary>
/// <param name="vehicleId">The unique identifier of the vehicle.</param>
/// <returns>A collection of maintenance records.</returns>
Task<IEnumerable<MaintenanceRecord>> GetMaintenanceRecordsAsync(Guid vehicleId);
```

**Rationale**: Enables IntelliSense documentation and improves code discoverability for team members.

## Technical Stack

### Technology Requirements

- **Framework**: .NET 8
- **UI**: Blazor Web App (Interactive Server render mode, Global)
- **Database**: SQLite with Entity Framework Core
- **Connection String**: Stored in Presentation/appsettings.json
- **Dependency Injection**: Extension methods (e.g., `RegisterInfrastructure`, `RegisterApplication`)
- **Testing**: xUnit/NUnit/MSTest with Moq/NSubstitute for mocking
- **Nullability**: Enabled (`<Nullable>enable</Nullable>`)

### Project Structure Standard

```
Solution (.sln)
├── [ProjectName].Presentation
│   ├── Components/
│   │   ├── Layout/
│   │   │   ├── MainLayout.razor
│   │   │   └── NavMenu.razor
│   │   ├── Pages/
│   │   │   └── [All page components]
│   │   ├── App.razor
│   │   ├── Routes.razor
│   │   └── _Imports.razor
│   ├── appsettings.json (with SQLite connection string)
│   └── Program.cs
├── [ProjectName].Application
│   ├── DTOs/
│   ├── Extensions/
│   ├── Interfaces/
│   └── Services/
├── [ProjectName].Infrastructure
│   ├── Data/
│   │   └── AppDbContext.cs
│   ├── Repositories/
│   └── Extensions/ (e.g., RegisterInfrastructure)
└── [ProjectName].Domain
    ├── Entities/
    └── Interfaces/
```

**Rationale**: Follows Visual Studio 2022+ conventions and Clean Architecture best practices.

### Naming Conventions

- **Solution**: `[ProjectName].sln` (e.g., `AutoOnderhoud.sln`)
- **Projects**: `[ProjectName].[Layer]` (e.g., `AutoOnderhoud.Domain`)
- **Async Methods**: `[MethodName]Async` (e.g., `GetVehicleAsync`)
- **Interfaces**: `I[Name]` (e.g., `IVehicleService`, `IVehicleRepository`)
- **DTOs**: `[Entity][Purpose]Dto` (e.g., `VehicleCreateDto`, `MaintenanceRecordDto`)

## Definition of Done

A feature is considered "done" when ALL of the following criteria are met:

1. ✅ **Tests Green**: All unit tests pass without errors
2. ✅ **Build Green**: Solution builds without warnings or errors
3. ✅ **Use Case Implemented**: Application layer service(s) implement the complete use case
4. ✅ **Infrastructure Complete**: Repository implementations and DbContext configuration in place
5. ✅ **UI Connected**: Presentation layer page(s) successfully invoke service interfaces and display results
6. ✅ **Error Handling**: Centralized error handling in Presentation layer displays user-friendly messages
7. ✅ **XML Documentation**: All public services/interfaces/repositories documented
8. ✅ **Async Conventions**: All I/O methods use async/await with proper naming

**Rationale**: Ensures consistent quality and completeness across all features.

## Error Handling & Logging

### Centralized Error Display

- Presentation layer MUST have a centralized error handling mechanism (e.g., ErrorBoundary, global try-catch in Program.cs)
- User-facing errors MUST be displayed in Dutch with clear, actionable messages
- Technical exceptions MUST be logged with full stack traces

### Logging Requirements

- Use `ILogger<T>` from Microsoft.Extensions.Logging
- Log levels:
  - **Error**: Exceptions, data validation failures, critical business rule violations
  - **Warning**: Deprecated method usage, soft delete operations
  - **Information**: Service method entry/exit (for critical operations only)
  - **Debug**: Detailed diagnostic information (disabled in production)

**Rationale**: Provides consistent user experience and enables effective debugging.

## Governance

### Constitution Authority

This constitution supersedes all other development practices and guidelines. In case of conflict between this document and other documentation, this constitution takes precedence.

### Amendment Process

1. Amendments MUST be proposed with clear rationale
2. Version number MUST be incremented according to semantic versioning:
   - **MAJOR**: Backward-incompatible principle removal or redefinition
   - **MINOR**: New principle added or material expansion of existing guidance
   - **PATCH**: Clarifications, typos, non-semantic refinements
3. All dependent templates (plan-template.md, spec-template.md, tasks-template.md) MUST be updated to reflect amendments
4. Amendment history MUST be tracked in Sync Impact Report (HTML comment at top of this file)

### Compliance Verification

- All pull requests MUST verify compliance with applicable principles
- Code reviews MUST explicitly check for:
  - Clean Architecture layer violations
  - Missing async/await on I/O operations
  - Business logic in Blazor components
  - Missing XML documentation on public interfaces
  - Entities missing base properties (Id, CreatedDate, etc.)
  - Direct DbContext usage outside repositories

### Complexity Justification

Any deviation from these principles MUST be documented in the implementation plan with:

- Clear explanation of why the principle cannot be followed
- Evidence that simpler alternatives were considered and rejected
- Mitigation strategy to minimize impact

**Rationale**: Ensures architectural consistency while allowing pragmatic exceptions when truly necessary.

---

**Version**: 1.0.0 | **Ratified**: 2025-01-21 | **Last Amended**: 2025-01-21
