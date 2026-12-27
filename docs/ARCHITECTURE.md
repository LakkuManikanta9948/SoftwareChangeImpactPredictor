# ChangeGuard AI — Architecture

## Project structure (aligned with Portfolio)

    ChangeGuard.sln
    ChangeGuard.Models/
      ApplicationUser.cs
      ApplicationRole.cs
      Organisation.cs
      OrganisationMember.cs
      OrganisationRoles.cs
      Core/DatabaseContext.cs
      Migrations/
      Projects/
      Repositories/
      Analysis/
      Risks/
    ChangeGuard.Service/
      Organisations/
      Projects/
      GitHub/
      Indexing/
      CodeAnalysis/
      ImpactAnalysis/
      Reporting/
    ChangeGuard.UI/
      Controllers/
      Models/
      Views/
      Services/
      wwwroot/
    ChangeGuard.Tests/
      Unit/
      Integration/
      Security/
      Architecture/
    ChangeGuard.Database/
      Scripts/
      Stored Procedures/
      Views/
    ChangeGuard.API/
      Controllers/
      Contracts/
      Middleware/
    ChangeGuard.Worker/
      Jobs/
      Processors/
    docs/

The four core projects follow Portfolio's Models / Service / UI / Tests arrangement. ChangeGuard.Database mirrors Portfolio.Database. API and Worker are additional executable hosts because the product needs integration endpoints and asynchronous repository analysis.

## Dependency rules
- Models owns domain and persistence types; it does not reference host projects.
- Service owns application use cases and may reference Models.
- UI, API and Worker are composition roots and reference Service/Models.
- External systems are accessed through abstractions.
- Tenant scope is derived from authenticated organisation membership, never trusted solely from caller-supplied organisation IDs.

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
Every finding stores repository ID, commit SHA, file path, symbol identity, source line span, relationship kind, confidence class and analyzer version. Direct, statically resolved, heuristic and unresolved findings remain separate.

## Tenant isolation
All organisation-owned records carry OrganisationId. Queries are scoped by authenticated membership. Background jobs revalidate tenant/repository ownership before execution.
