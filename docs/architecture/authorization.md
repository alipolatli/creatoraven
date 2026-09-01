# Authorization Architecture

Read this document only for authentication, authorization, invocation-security, Subject/Workload, Role/Permission, boundary/resource, or authorization-pipeline work. Global context and checkpoint remain in [`PROJECT_CONTEXT.md`](../../PROJECT_CONTEXT.md).

## Status

Business authorization work is currently **parked**. Authentication, persistent authorization-subject foundations, and HTTP invocation-subject resolution exist; business roles, permissions, assignments, evaluation, and `AuthorizationBehavior` do not.

Do not expose or describe a write operation as production-authorized until this work resumes.

## Accepted Concepts

Authentication, authorization, and business invariants are separate:

- Authentication establishes a technical principal.
- Authorization decides whether the resolved Subject may perform an operation on the relevant resource/boundary.
- Business invariants decide whether an authorized operation is valid in current business state.

Trigger, Identity, authenticated `ClaimsPrincipal`, Authorization Subject, and Delegation are different concepts.

- Trigger says how execution began; it is not identity or permission.
- User and Workload are the accepted Authorization Subject kinds.
- Agent, LLM, Automation, Event, Job, and Workflow are execution mechanics, not identities or authorities.
- Human-triggered AI continues under the human Subject unless explicit delegation changes it.
- Autonomous execution requires a provisioned Workload Subject.
- Delegation, when introduced, must preserve the authenticated principal and be explicit and auditable.

## Implemented Foundation

- ASP.NET Core Identity Core owns human accounts, password/account mechanics, and the role-less user store.
- JWT Bearer is the HTTP authentication transport. Tokens carry stable user identity, not business roles, permissions, Teams, grants, or boundaries.
- Public self-registration is not exposed; trusted User and Workload provisioning is not implemented.
- `identity.authorization_subjects` is the persistent grantable root with User and Workload kinds and Active/Disabled status.
- `ApplicationUser` and `Workload` use shared primary keys that also reference the persistent Subject root.
- The runtime `InvocationContext` carries `InvocationTrigger` and a nullable runtime Subject value (`Id` and kind). It is distinct from the persistent entity and carries no grants.
- HTTP middleware resolves the authenticated user ID into a User runtime Subject without querying business authorization state.
- Non-HTTP Workload resolution is not implemented.

Login-time Active-status checking does not replace authorization-time enforcement for already-issued tokens. Active persistent Subject enforcement is required before granting future business access.

## Invocation Model

```text
Trigger adapter
-> trusted principal resolution
-> Authorization Subject
-> scoped InvocationContext
-> Command / Query
-> authorization evaluation
```

`InvocationContext` must remain trigger-independent. Business modules must not depend on `HttpContext`, cookies, JWT parsing, or `ClaimsPrincipal`. A future non-HTTP adapter initializes the same scoped context after resolving its trusted Workload or delegated Subject.

## Permission, Role, and Boundary Direction

- An Operation is a Command/Query use case; it is not a Permission.
- A Permission is an atomic, code-defined business capability owned by a business module.
- Permission semantics are not dynamically invented in the database and are not ASP.NET Identity claims.
- A Role is a reusable, DB-managed set of known permission keys. It carries no boundary.
- A Role Assignment conceptually associates Subject + Role + concrete module-owned Boundary.
- Business Roles and Permissions are not ASP.NET Identity Roles/Claims.
- Default deny is mandatory. V1 has no explicit deny, permission inheritance, implication graph, or direct-permission-grant model.

A Resource is what the operation acts upon. A Boundary is the business area in which a Role Assignment applies. They are not automatically the same concept.

Venture is an **ACCEPTED** concrete authorization boundary: grants can differ independently between Ventures. ContentProgram is not currently a separate boundary. ChannelAccount remains a future Distribution candidate.

Do not introduce generic `ScopeType`/`ScopeId`, `ResourceType`/`ResourceId`, polymorphic assignment keys, a generic boundary table, or a custom IAM DSL/engine.

## ASP.NET Core Authorization Direction

ASP.NET Core Authorization remains the preferred evaluation engine:

- `IAuthorizationService`
- `IAuthorizationRequirement`
- `AuthorizationHandler`
- resource-based authorization
- policy/requirement composition

Business permission and boundary semantics stay in their owning modules. Infrastructure may provide application-wide execution mechanics but must not know Ventures permission keys or resource topology.

Conceptual flow:

```text
Mediator pipeline
-> ValidationBehavior
-> future thin authorization bridge
-> IAuthorizationService
-> module-owned requirements/handlers
-> Command/Query Handler
```

The exact `AuthorizationBehavior` contract and denial transport are **DEFERRED**. Do not force denial into generic `ErrorOr<T>` with reflection, `dynamic`, response fabrication, or runtime type tricks.

## Cross-Module Authorization

An operation may require capabilities owned by more than one module. The owning operation may compose requirements, but it must not duplicate another module's permission or boundary semantics.

The exact cross-module composition mechanics are **DEFERRED** until a real Research/autonomous operation requires them. `AuthorizationContributor`, `AuthorizationPlan`, `AuthorizationCheck`, or any other explored abstraction is not accepted architecture.

Do not create a global authorization mega-service, custom boolean-expression language, or generic policy engine. ALL semantics are the simple default; introduce ANY/complex composition only for a demonstrated operation.

## Deliberately Not Implemented

- Trusted User and Workload provisioning
- Workload identity granularity and non-HTTP resolution
- Business Permission catalogues
- Role, RolePermission, and concrete RoleAssignment persistence
- Team membership and Team grants
- Venture authorization evaluation
- `AuthorizationBehavior` and authorization-denial adapter mapping
- Delegation/effective-actor persistence
- Cross-module authorization composition
- Authorization caching, explicit deny, boundary hierarchy, and generic ALL/ANY models

## Active Revisit Triggers

- **Research/autonomous workflow:** revisit Workload provisioning, invocation resolution, delegation needs, and cross-module composition when the first real autonomous Research operation is designed.
- **First protected business write:** finalize Active-subject enforcement, denial transport, and the minimum authorization pipeline before exposing it.
- **Ventures authorization resumes:** define only the minimum Venture permission, Role, and Subject + Role + Venture assignment required by a real operation.
- **Distribution channel operation:** evaluate ChannelAccount as a concrete boundary when subjects need independent grants per account/channel.
- **Team:** revisit only when multiple humans need shared grants.
- **Explicit deny:** revisit only when a real broader grant needs a narrower exception.

Accepted architecture remains in force until an explicit review changes it; a revisit trigger opens review but does not silently replace a decision.
