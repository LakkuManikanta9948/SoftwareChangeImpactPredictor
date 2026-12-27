# Implementation Plan

## Phase 1 — Foundation
- Solution and project structure.
- SQL Server EF Core persistence and migrations.
- Identity authentication and six application roles.
- Organisation creation, membership and tenant-scoped access.
- MVC account and organisation workflows.
- API and Worker host baseline.
- Unit/integration tests for permissions and tenant isolation.

## Phase 2 — GitHub and indexing
- Secure GitHub App/OAuth connection and encrypted credential storage.
- Repository registration and least-privilege access.
- Webhook signature validation.
- Background indexing lifecycle and retention controls.

## Phase 3 — Roslyn analysis
- Discover solutions/projects and compile C# syntax/semantic models.
- Extract symbols, invocation edges, controllers/routes, EF entities and tests.
- Store evidence, analyzer metadata and unresolved dependencies.

## Phase 4 — Change impact
- Resolve base/head SHAs and calculate Git diff.
- Map changed symbols to dependency graph.
- Classify direct, indirect, heuristic and unresolved impact.

## Phase 5 — Extended impact
- API consumers, database schema/migrations, Razor views and workflow metadata.
- Evidence-backed relationships only; unsupported inference remains heuristic.

## Phase 6 — Risk and regression
- Explainable risk factors and thresholds.
- Existing test matching and additional scenario recommendations.
- Build/test execution evidence attached to reports.

## Phase 7 — Product experience
- Dashboard, dependency explorer, PR Guardian, reports, exports and notifications.
- Historical change intelligence and reviewer workflows.

## Phase 8 — Hardening and delivery
- Tenant-isolation suite, rate limits, secret redaction and performance tests.
- Docker, deployment, backup/restore and operational documentation.

## Verification policy
A phase is complete only when its code builds and relevant automated tests execute successfully. Unexecuted tests are reported as not verified.
