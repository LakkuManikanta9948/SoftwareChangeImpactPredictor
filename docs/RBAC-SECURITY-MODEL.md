# ChangeGuard AI RBAC Security Model

## Role scopes
The system defines 15 system roles across platform, organisation, and project scopes. Platform roles are never assignable through organisation membership or custom organisation roles. Organisation and project memberships are independent and project membership is explicitly time-bound when required.

## Enforcement contract
- Deny by default: callers must obtain a positive permission decision.
- Use `IPermissionService.HasPermissionAsync` in application services and API/MVC authorization handlers; UI visibility is convenience only.
- Query project resources by both resource ID and the caller's authorised organisation/project membership. Never load by ID alone and authorise afterwards.
- Background jobs must carry an explicit tenant and initiating actor context, then re-check current permission and membership at execution time. Do not trust serialized role claims.
- Exports and source evidence use the same permission and tenant-scoped query rules as interactive views.

## Overrides
Overrides are scoped to a user and optionally an organisation/project, include a reason and grantor, and may expire. Project-specific overrides take precedence over organisation/global overrides. Explicit deny overrides take precedence over role grants.

## Sensitive platform support access
Platform administration does not imply source-code access. Source evidence access must use a separate, approved, reason-bound, time-limited support-access grant and emit immutable audit events. This capability is intentionally not granted by the standard platform roles.

## Approval workflow
Approval steps are persisted with sequence, required permission, actor, decision, timestamp, comments, and evidence. Steps start Pending; no role or workflow automatically approves a step. Rejection and resubmission state transitions must be implemented by the workflow service.

## Required integration work
The schema and permission evaluator are the RBAC foundation. Controllers, API endpoints, services, resource query handlers, background jobs, role seeding, and UI dashboard routing must call this evaluator before sensitive operations. Do not consider RBAC production-complete until the SQL migration is applied and integration/browser tests exercise every role and resource boundary.
