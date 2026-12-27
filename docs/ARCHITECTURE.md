# ChangeGuard AI — Architecture

The solution follows the Portfolio repository's layered pattern (Models, Service, UI and Tests), extended with API and Worker hosts.

    ChangeGuard.sln
    src/
      ChangeGuard.Models/       Identity, Organisations, Projects, Repositories, Analysis, Risks, Persistence, Migrations
      ChangeGuard.Service/      Authentication, Organisations, Projects, GitHub, Indexing, CodeAnalysis, ImpactAnalysis, Reporting
      ChangeGuard.UI/           Areas, Controllers, Views, ViewModels, wwwroot
      ChangeGuard.API/          Controllers, Contracts, Middleware
      ChangeGuard.Worker/       Jobs, Processors
    tests/ChangeGuard.Tests/    Unit, Integration, Security, Architecture
    docs/

## Dependency rules
- Models owns domain and persistence types; it must not reference host projects.
- Service owns application use cases and may reference Models.
- UI, API and Worker are composition roots and may reference Service and Models.
- External systems are accessed through abstractions and replaceable implementations.
- Tenant scope comes from authenticated organisation membership, never only from a caller-supplied organisation ID.

## Analysis pipeline
1. Register repository and securely authorize GitHub access.
2. Enqueue indexing with tenant, repository and commit identifiers.
3. Fetch source into an isolated temporary workspace.
4. Discover solutions/projects and create Roslyn compilations.
5. Extract symbols, invocation edges, routes, EF metadata and test references.
6. Persist graph relationships with source evidence and unresolved markers.
7. Compare base/head snapshots and traverse evidence-backed relationships.
8. Calculate explainable risk indicators and regression recommendations.
9. Generate reports; AI may explain stored findings but cannot create facts.

## Evidence
Each finding retains repository ID, commit SHA, file path, symbol identity, source line span, relationship kind, confidence class and analyzer version. Direct, statically resolved, heuristic and unresolved findings remain separate.

## Tenant isolation
All organisation-owned records carry OrganisationId. Queries must be scoped by authenticated membership. Background jobs revalidate tenant/repository ownership before execution.
