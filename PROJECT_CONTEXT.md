# Creatoraven Project Context

This file is the concise source of truth for accepted architecture decisions and the current project checkpoint. It is not a tutorial, meeting log, or speculative design document.

## 1. Product Purpose

Creatoraven is not a SaaS product. It is an owner-operated, AI-assisted content production and monetization platform.

Through multiple Ventures, Creatoraven aims to:

- Produce content in formats such as articles, images, videos, shorts, and scripts.
- Publish content across different channels.
- Generate views, traffic, advertising, affiliate, and sponsor revenue.
- Use publication results to improve future content decisions.

Example Ventures:

- KidsWorld
- CommerceMedia
- DevArchitecture
- TravelStories

## 2. Accepted Business Modules

- Ventures
- Research
- Content
- Distribution

A new business module may be added only when an independent business purpose, ownership, and result emerge. Technical complexity or a separate lifecycle alone is not sufficient.

## 3. Supporting AI Capability

AI is not a business module. It is a horizontal Supporting AI Capability used by business modules.

Business modules own:

- Business intent and meaning.
- Business rules and required business context.
- Business acceptance and accepted results.

Use-case-specific AI orchestration remains under the ownership of the relevant business use-case.

The generic AI capability supplies provider/model invocation, structured-output mechanics, tool-calling mechanics, retrieval primitives, text/image/video/audio generation primitives, and other technical AI concerns. It does not own business meaning.

Orchestration will initially be code-defined. There is no generic workflow engine, and not every orchestration step is an entity.

Future .NET AI integrations should prefer `Microsoft.Extensions.AI` for common AI primitives and Microsoft Agent Framework when genuinely agentic orchestration is required. AI tools and workflows must call the same application Commands/Queries as other entry points; they do not own or bypass business rules. Do not add these frameworks before a real AI use-case requires them.

## 4. Workflow / Automation Distinction

- **AI Capability:** Performs technical AI operations.
- **Use-case AI Orchestration:** Coordinates the AI steps required by one business use-case.
- **Business Workflow:** Coordinates multiple business operations.
- **Automation:** Determines when, or from which trigger, a workflow or use-case runs.

Their detailed infrastructure models have not been designed.

## 5. Authentication / Authorization V1

Authentication, authorization, and business invariants are separate:

- Authentication establishes the caller's technical identity.
- Authorization decides whether the resolved subject has the required permissions for the relevant business resources and boundaries.
- Business invariants decide whether an authorized operation is currently valid.

Authorization must exist before the first production HTTP write operation is exposed. Its business model evolves incrementally from real use-cases; do not add an allow-all substitute or a generic IAM framework.

### Execution Model

An Operation is a trigger-independent Command/Query use-case with one owning business module. It is not a Permission. An Operation may require one or more permissions, including permissions owned by other modules.

```text
Trigger
-> Authentication / trusted principal resolution
-> Invocation context
-> Mediator
-> ValidationBehavior
-> AuthorizationBehavior
-> IAuthorizationService
-> Handler
-> Business invariants
-> Persistence
```

Authorization must not be distributed through business handlers. `AuthorizationBehavior` is a thin bridge to ASP.NET Core authorization, not an authorization engine.

### Identity and Subjects

Trigger, Identity, Authenticated Principal, Authorization Subject, and Delegation are distinct.

- A User may be both an authenticated principal and an authorization subject.
- A Team may receive role assignments but is not a runtime principal.
- System/Service identities are workload identities and need not be modeled as human Identity users.
- An LLM is not an identity, subject, authority, or permission source.
- A Trigger identifies how execution started; it is neither identity nor permission.
- Delegation must preserve the real authenticated principal and be explicit and auditable.

ASP.NET Core Identity owns human accounts, credentials, login, external login, and account security. Its Role/Claim store is not the source of truth for Creatoraven business roles, permissions, boundaries, or assignments.

ASP.NET Core Identity and authentication are application-wide technical capabilities owned by `Creatoraven.Infrastructure.Authentication`. There is no Identity business module or `Creatoraven.Modules.Identity` project. Identity persistence uses the `identity.*` schema through a role-less `IdentityUserContext<ApplicationUser, Guid>`; ASP.NET Core Identity's Role/UserRole/RoleClaim tables are intentionally excluded from the EF model. The shared EF context is named `AppDbContext` (renamed from `CreatoravenDbContext`).

### Permissions and Roles

A Permission is a code-defined atomic business capability owned by its business module. Permission semantics cannot be invented dynamically in the database. DB-managed Roles may reference only known code-defined permission keys.

Naming direction is `module.resource.action`, for example `ventures.content-program.create`, `content.work.read`, and `distribution.publication.publish`; exact naming is verified when the first catalogue is implemented.

V1 has no permission inheritance, implication graph, hidden `manage -> create/update/delete` expansion, or primary direct-user permission grants. Do not create generic permissions merely to simplify authorization infrastructure.

A Role is a reusable, potentially DB-managed permission set. It carries no Boundary. In V1, a Role contains permissions meaningful for one boundary family; do not combine incompatible Venture-family and ChannelAccount-family permissions into a mega role. Cross-module operations compose multiple grants instead.

### Resources, Boundaries, and Assignments

A Resource is the business object an Operation acts upon. A Boundary is the business authorization area in which a Role Assignment applies; they are not the same concept.

```text
Subject + Role + Concrete Boundary -> Grants
```

Concrete boundary semantics belong to the owning business module. Prefer module-owned boundaries and concrete foreign keys over a generic `ScopeType + ScopeId` persistence model.

Strong current boundary candidates are Venture and ChannelAccount. A level becomes a boundary candidate when the same Subject's permissions on two resources at that level must vary independently. ContentProgram, ContentWork, and Research-specific boundaries are not yet justified.

Operations should identify business Resources where possible. The owning module's authorization logic may resolve a Resource to its applicable Boundary, such as `ContentWork:847 -> Venture:KidsWorld`. Features should not hard-code generic boundary topology. No automatic boundary hierarchy engine is planned.

Role Assignment conceptually associates a User, Team, or System/Service Subject with a Role and a concrete Boundary. Preferred persistence direction is module-owned assignment data with real boundary foreign keys, such as VentureRoleAssignment and ChannelAccountRoleAssignment; exact schema is not decided.

### Teams and Effective Authorization

V1 Team semantics are flat:

```text
User -> Team Membership
Team -> Role Assignment -> Boundary
```

Effective grants are the union of active direct Role Assignments and active Team Role Assignments. Nested Teams are not supported initially.

Evaluation combines the authenticated principal, resolved authorization subject, direct and Team grants, Roles, Permissions, concrete Boundaries, Resource-to-Boundary relationships, and optional Delegation context. Default deny is mandatory: absence of a matching grant means Deny. V1 has no explicit deny and no cross-request authorization cache.

### Operation Requirements and Cross-Module Authorization

Operation requirements are code-defined and use ALL semantics by default. An owning operation may compose requirements from multiple modules but must not reimplement their permission or boundary semantics.

Preferred direction:

```text
Operation requirement composition
-> ASP.NET Core IAuthorizationService
-> module-owned IAuthorizationRequirement / AuthorizationHandler semantics
-> Allow or Deny
```

Cross-module authorization is first-class. Permission semantics remain with the permission-owning module; Boundary semantics remain with the Boundary-owning module. Do not create a global authorization mega service, custom IAM DSL, or generic boolean-expression engine. ANY or complex composition is revisited only for a real use-case.

### Built-in Mapping, Failures, and Triggers

Use ASP.NET Core Identity for human authentication, ASP.NET Core Authentication for `ClaimsPrincipal`, and ASP.NET Core Authorization (`IAuthorizationService`, `IAuthorizationRequirement`, `AuthorizationHandler`, resource-based authorization, and policy composition) for evaluation.

```text
Input contract rejection -> FluentValidation.ValidationException
Authorization rejection  -> execution-boundary rejection before Handler
Expected business result -> ErrorOr<T>
Unexpected technical fault -> Exception
```

Do not force authorization rejection into generic `ErrorOr<T>` with reflection, `dynamic`, or runtime type hacks. The exact authorization rejection transport is not decided.

HTTP, AI Tool, Agent, Automation, Event, and Internal triggers must reach the same Command/Query authorization pipeline. AI Tool and Agent triggers do not gain elevated authority. Automation uses its own workload grants or explicit delegation; delegation persistence is deferred.

### Authorization Decision Register

| ID | State | Topic / Current stance | Revisit When | Depends On |
|---|---|---|---|---|
| AUTH-A01 | ACCEPTED | Built-in-first ASP.NET Core authorization; no custom IAM engine/DSL | Explicit user decision to replace the authorization engine | ASP.NET Core |
| AUTH-A02 | ACCEPTED | Resource-scoped RBAC with code-defined module-owned atomic Permissions | First permission catalogue implementation validates naming/details | Business modules |
| AUTH-A03 | ACCEPTED | Dynamic reusable Roles carry no Boundary and use one compatible boundary family in V1 | Real role requires permissions from incompatible boundary families | Role administration |
| AUTH-A04 | ACCEPTED | Role Assignment = Subject + Role + concrete module-owned Boundary; no generic `ScopeType + ScopeId` V1 model | Explicit architecture review | Subjects / Roles / Boundaries |
| AUTH-A05 | ACCEPTED | User direct Role grants and Team Role grants compose; default deny; no explicit deny initially | Explicit-deny revisit trigger occurs | Team / Assignments |
| AUTH-A06 | ACCEPTED | Operations define one or more code-defined requirements with ALL semantics and may compose cross-module permissions | First real ANY requirement | Operations |
| AUTH-A07 | ACCEPTED | Thin AuthorizationBehavior bridges Mediator to IAuthorizationService; Identity Role is not business authorization source of truth | AuthorizationBehavior implementation review | Execution / Identity |
| AUTH-P01 | PROVISIONAL | Venture is a concrete Boundary | Implementing CreateContentProgram authorization | Ventures |
| AUTH-P02 | PROVISIONAL | ChannelAccount is a concrete Boundary | Distribution introduces its first real channel/account operation | Distribution |
| AUTH-P03 | PROVISIONAL | Boundary assignments use module-owned tables with concrete foreign keys | Designing the first Venture Role Assignment persistence | Boundary-owning module |
| AUTH-P04 | PROVISIONAL | Resource-to-Boundary resolution belongs to owning-module authorization logic | Implementing CreateContentProgram authorization, then the first indirect Resource-to-Venture case | Owning module |
| AUTH-P05 | PROVISIONAL | A common Subject representation links User, Team, and System/Service grants | Designing minimum authentication/access-control persistence | Identity / Access control |
| AUTH-P06 | PROVISIONAL | Permission-to-boundary-family compatibility is validated | Implementing the first Role creation/editing use-case | Roles / Permission catalogue |
| AUTH-P07 | PROVISIONAL | AuthorizationBehavior contract and rejection transport | After the first IAuthorizationService requirement spike and before AuthorizationBehavior implementation | Execution / Error model |
| AUTH-P08 | PROVISIONAL | Cross-module composition uses ASP.NET requirements and module-owned handlers | First operation genuinely requires permissions owned by multiple modules | Multiple business modules |
| AUTH-P09 | ACCEPTED | Human authentication transport = ASP.NET Core Identity's built-in HTTP API (`AddIdentityApiEndpoints<ApplicationUser>().AddEntityFrameworkStores<AppDbContext>()`, `MapIdentityApi<ApplicationUser>()` under `/auth`); browser flow uses the built-in `Identity.Application` cookie via `POST /auth/login?useCookies=true`, verified end-to-end. No custom JWT, refresh-token store, or custom login/register/logout handler exists (logout is a two-line `SignInManager.SignOutAsync()` adapter, also verified end-to-end) | Explicit architecture review | Infrastructure.Authentication |
| AUTH-P10 | PROVISIONAL | `Identity.Application` cookie kept at ASP.NET Core's default `SameSite=Lax` / `Secure=SameAsRequest` / `HttpOnly=true`; not overridden | Next.js frontend deployment/origin topology is defined (same-site vs cross-site to the API decides whether `SameSite=None; Secure` and CORS-with-credentials become necessary) | Infrastructure.Authentication / future Next.js deployment |
| AUTH-D01 | DEFERRED | Full Permission catalogue | First authorized operation defines its minimum Permission; expand only per real operation | Business operations |
| AUTH-D02 | DEFERRED | Full Boundary catalogue | A real operation cannot use an accepted concrete Boundary | Business resources |
| AUTH-D03 | DEFERRED | ContentProgram Boundary | Same Subject needs different grants across Content Programs | Ventures / Content |
| AUTH-D04 | DEFERRED | ContentWork Boundary | Same Subject needs different grants across Content Works and Venture resolution is insufficient | Content |
| AUTH-D05 | DEFERRED | Research-specific Boundary | Research use-cases require independently varying grants | Research |
| AUTH-D06 | DEFERRED | Team implementation and membership lifecycle | A second human user or group-based access use-case requires shared grants | Identity / Access control |
| AUTH-D07 | DEFERRED | Nested Teams | A real organizational case cannot be expressed with flat Teams | Team |
| AUTH-D08 | DEFERRED | Delegation persistence and EffectiveActor mechanics | Before the first autonomous/delegated AI Agent or Automation operation | Automation / AI |
| AUTH-D09 | DEFERRED | Explicit deny | A broader inherited grant needs a real exception that narrower assignments cannot express | Grant evaluation |
| AUTH-D10 | DEFERRED | Direct Permission grants | A real exception cannot reasonably be represented by a narrow Role | Role administration |
| AUTH-D11 | DEFERRED | Generic Boundary hierarchy/inheritance engine | Parent/child permissions must vary and explicit Resource-to-Boundary resolution is insufficient | Multiple modules |
| AUTH-D12 | DEFERRED | Generic ALL/ANY expression model | A real requirement cannot be represented by ALL or simple ASP.NET handler composition | Operation authorization |
| AUTH-D13 | DEFERRED | Cross-request authorization caching | Measured authorization workload requires caching and invalidation/versioning is designed | Operations |
| AUTH-D14 | DEFERRED | Exact authorization persistence schema | Minimum Subject, Role, Venture assignment, and authentication models are accepted | Persistence |
| AUTH-D15 | DEFERRED | Exact authorization folder structure | First authorization components make change-locality and ownership concrete | Repository organization |

### Minimum Implementation Order

0. Repository housekeeping completed: temporary proof code is removed, the build is clean, and `MSG0005` remains local until the real Handler exists.
1. Add human authentication with ASP.NET Core Identity and decide default/fallback HTTP authentication behavior.
2. Add minimum invocation identity context: authenticated `ClaimsPrincipal` access and current User Subject resolution only.
3. Define the minimum code Permission catalogue mechanism, Role, RolePermission, and Subject representation.
4. Validate Venture as the first concrete Boundary through CreateContentProgram.
5. Design the first concrete User + Role + Venture assignment; do not use `ScopeType + ScopeId`.
6. Spike the first ASP.NET Core requirement/handler with Resource-to-Venture resolution and `IAuthorizationService`.
7. Decide authorization rejection transport without a generic `ErrorOr<T>` hack.
8. Implement the thin `AuthorizationBehavior` bridge.
9. Verify CreateContentProgram authorization end to end.
10. Expose its HTTP endpoint only after authentication and authorization are enforced.

Step 1 scope note: the human authentication technical foundation (ASP.NET Core Identity, EF store, `identity.*` schema) and the default/fallback HTTP authentication transport are both Implemented. Transport = ASP.NET Core Identity's built-in HTTP API (`AddIdentityApiEndpoints`/`MapIdentityApi<ApplicationUser>` under `/auth`, browser cookie via `?useCookies=true`); see `AUTH-P09` (ACCEPTED) and `AUTH-P10` (PROVISIONAL, cookie `SameSite` pending Next.js topology). No custom JWT, refresh-token infrastructure, or custom login/register/logout handler exists.

Do not implement Team, ChannelAccount, delegation, or cross-module authorization before their concrete revisit triggers.

## 6. Ventures — Accepted Business Boundary

Ventures owns the top-level business initiatives that aim to generate audience, traffic, views, and revenue through content.

Accepted core concepts:

```text
Venture
└── Content Program
```

A Venture is the top-level business/content initiative, such as KidsWorld.

A Content Program is a persistent production approach maintained under a Venture for repeated content production. Examples include Dino Adventures, Educational Shorts, Buying Guides, and Product Comparisons.

A Content Program is not necessarily a Series. It may have series characteristics, but Series is not currently a separate generic model.

Ownership boundaries:

- Candidate Topic/Idea and Content Work belong to Content.
- Research findings and evidence belong to Research.
- Publication, publication performance, and realized monetization belong to Distribution.

## 7. Ventures — Venture Context

Accepted first-pass business data:

- Id
- Name
- Purpose
- Audience
- Positioning
- Thematic Scope
- Common Content Rules
- Target Channels
- Monetization Goals
- Lifecycle Status

Lifecycle states: Draft, Active, Paused, Closed. Transition rules are not finalized.

## 8. Ventures — Content Program Context

Accepted generic first-pass business data:

- Id
- VentureId
- Name
- Purpose
- Audience
- Editorial Direction
- Tone
- Thematic Scope
- Content Rules
- Formats
- Target Channels
- Lifecycle Status

A Content Program has no business meaning without its Venture and has its own lifecycle.

Pausing a Venture may leave each Content Program's own status unchanged. The Content use-case decides whether production can start by using Venture and Content Program context. Ventures must not contain Content use-case behavior such as `CanStartContentProduction()`.

## 9. Specialized Creative Context — Deferred

Some programs, such as Dino Adventures, have real program-level needs:

- Recurring characters.
- Shared world or universe.
- Visual continuity.
- Character or narrator voice identity.
- Program-level creative continuity.

Their ownership remains with Ventures while they describe program-level creative identity. They are not meaningful for every Content Program and will not be added as nullable fields to the generic model. Their technical model will be designed later from a real KidsWorld production use-case.

Episode-to-episode story events and state belong to Content. For example, Episode 2 continuing from Episode 1's encounter in space is Content continuity.

## 10. Cross-Venture Validation

The generic Content Program concept was validated against KidsWorld, CommerceMedia, DevArchitecture, and TravelStories.

Generic information retained across these scenarios:

- Audience
- Purpose
- Editorial Direction
- Tone
- Thematic Scope
- Content Rules
- Formats
- Target Channels
- Status

Character, world, series, and story-specific needs are not part of the generic model.

## 11. Technical Stack

- .NET 10
- ASP.NET Core
- EF Core 10
- Npgsql 10
- PostgreSQL
- Modular Monolith
- Multi-project physical module boundaries
- Minimal API
- Single deployable application
- Single PostgreSQL database
- No tactical DDD patterns
- No MediatR
- martinothamar/Mediator is the accepted Command/Query execution direction
- No Clean Architecture ceremony
- No microservices
- No generic repository
- No premature abstraction

Later AI/search needs may use pgvector, embeddings, PostgreSQL full-text search, hybrid search, `jsonb`, and native PostgreSQL arrays. These capabilities are used only when a real owning-module need exists.

## 12. Persistence Architecture

- One PostgreSQL database.
- One `AppDbContext`.
- One migration sequence, EF model snapshot, and migration history.
- Module-based PostgreSQL schemas: `identity.*` for Infrastructure authentication persistence, plus `ventures.*`, `research.*`, `content.*`, and `distribution.*` for business modules.
- Relational identifiers use a project-wide snake_case naming convention; explicit database names are reserved for intentional deviations.
- `AppDbContext` is a technical composition point, not a business module.
- Database provider and naming-convention options are owned by Infrastructure registration and invoked by the API composition root; `AppDbContext` only composes the EF model.
- EF configuration ownership remains with the relevant module.
- The API supplies module assemblies to Infrastructure. `AppDbContext` applies their EF configurations through EF Core `ApplyConfigurationsFromAssembly(...)`; Infrastructure has no compile-time business-module reference.
- Migrations belong to `Creatoraven.Infrastructure/Persistence/Migrations` and use the API as startup/composition project. There is one migration sequence; no migration currently exists.

## 13. Persistence Modeling Principles

```text
Business meaning
-> data shape
-> PostgreSQL / EF capability
-> C# representation
```

- Scalar column: natural single-valued business data.
- Native array: small, homogeneous, parent-owned collections of atomic values.
- Typed complex type / `jsonb`: structured nested data without independent identity.
- Separate relational model: data with identity, lifecycle, foreign keys, constraints, or independent query needs.

Ventures first-pass scalar data includes names, descriptive context, and lifecycle status.

First-pass PostgreSQL `text[]` candidates:

- Venture: Common Content Rules, Target Channels, Monetization Goals.
- Content Program: Content Rules, Formats, Target Channels.

There is no validated generic `jsonb` requirement in Ventures. Do not assume structured Audience or Thematic Scope yet. Do not add GIN indexes before array-query needs are demonstrated.

### Database Documentation Convention

- Every persisted business property must have an EF Core `HasComment(...)` description.
- Comments describe business meaning, not C#, EF Core, or PostgreSQL implementation details.
- Comments must be concise and written in English.
- Do not merely repeat the property name.
- Foreign-key comments describe the business relationship represented by the identifier.
- This convention applies to future module entity configurations.

## 14. LifecycleStatus Persistence

Use a CLR `LifecycleStatus` enum and persist it as text. Do not create a PostgreSQL native enum. No lifecycle-status check constraint is currently configured.

Lifecycle transition rules have not been designed.

## 15. Cross-Module Persistence Principle

Creatoraven has one database, deployment, and migration lifecycle, with no plan to split modules across databases.

For real, persistent, required cross-module relationships, a PostgreSQL foreign key is accepted and may be the default.

Module ownership remains separate:

- Use an ID reference.
- Use a database foreign key when appropriate.
- Do not use cross-module EF navigations by default.
- Do not directly modify or own another module's model.

A foreign key does not imply a shared C# object graph. Do not assume cross-module cascade delete. Delete/archive behavior remains undecided.

Within Ventures v1, the required Content Program -> Venture foreign key uses `Restrict` as a first-pass safety decision. This prevents accidental cascade deletion; it does not settle the final delete/archive strategy.

## 16. Development Method

```text
small task -> implementation -> review -> understand -> next task
```

Agents must not move to the next abstraction level without the requested scope. Do not introduce abstractions, frameworks, generic workflows, generic metadata bags, or speculative models without a demonstrated need. Code is the primary implementation source of truth; this file records accepted decisions and the current checkpoint.

Prefer mature, actively maintained, production-proven libraries over custom infrastructure when they solve a demonstrated problem and fit the current stack. Do not add a library before its owning use-case exists.

## 17. Repository Organization

Accepted principles:

- Use a multi-project Modular Monolith with one deployable API host.
- Organize by business module first and vertical feature inside each module.
- Keep files that change together close together.
- Do not introduce a default Domain/Application/Infrastructure folder split.
- Keep module-owned models and EF configurations together.
- Keep feature-specific files in the corresponding feature folder and create only the files the use-case needs.
- Use explicit `Command` and `Query` terminology. Name handlers `CommandHandler` or `QueryHandler`, and responses `CommandResponse` or `QueryResponse`.
- Create a Validator only when the Command/Query has real contract-validation rules.
- Use martinothamar/Mediator's built-in Command/Query and handler abstractions; do not create custom request bases, mediator interfaces, or an operation executor.
- Each module exposes a minimal module registration/assembly marker and owns future endpoint mapping.
- Endpoint implementations and HTTP request DTOs stay beside the owning module feature; the API project does not own feature endpoints or transport DTOs.
- `Creatoraven.Api` is only the host and composition root: configuration, DI composition, middleware, module registration/mapping, and startup.
- `Creatoraven.Infrastructure` owns application-wide technical execution and persistence capabilities. It must not reference business modules or own their business semantics.
- `Creatoraven.Contracts` contains only real cross-module interfaces or integration-event contracts. It is not a Shared/Common/Utils project and currently contains no speculative contract.
- Add folders and abstractions only after a demonstrated need.

Feature naming uses `CreateXCommand`, `CreateXCommandHandler`, optional `CreateXCommandValidator`, `CreateXCommandResponse`, and `CreateXEndpoint`; queries use the corresponding `GetXQuery`, `GetXQueryHandler`, optional validator, response, and endpoint names. Do not generate unused template files.

Physical projects and dependency rules:

```text
Creatoraven.Api
├── Creatoraven.Infrastructure
├── Creatoraven.Modules.Ventures
├── Creatoraven.Modules.Research
├── Creatoraven.Modules.Content
└── Creatoraven.Modules.Distribution

Creatoraven.Modules.* -> Creatoraven.Infrastructure + Creatoraven.Contracts
Creatoraven.Infrastructure -> no business module
Creatoraven.Contracts -> no Infrastructure implementation or business module
Creatoraven.Modules.A -X-> Creatoraven.Modules.B
```

`Creatoraven.Infrastructure` does not reference Contracts until a real technical contract requires it. Modules may use the concrete `AppDbContext` and `Set<T>()` for their own entity types; no generic repository, UnitOfWork wrapper, module-specific DbContext, or module DbContext interface is introduced. Project references prevent a module from compiling direct access to another module's entity types.

Synchronous cross-module communication uses a narrow interface in `Creatoraven.Contracts`, implemented by the provider module. Asynchronous cross-module communication will use integration-event contracts in Contracts with technical delivery/outbox owned by Infrastructure. Create neither before a real use-case.

## 18. Operation Runtime Architecture

### Command/Query and Multi-Entry-Point Operations

- Every business action has one trigger-independent authoritative Command or Query handler.
- HTTP, AI Tool, Agent, Automation, Event, and Internal Call entry points act as adapters to the same Command or Query.
- Adapters own payload/envelope parsing, actor/context resolution, and protocol-specific input/output mapping.
- Adapters do not own business logic and do not access persistence directly.
- Command/Query, handler, response, required validator, and real adapters stay together under the corresponding vertical feature.
- Do not create adapters for trigger types that are not yet used.

Conceptual flow:

```text
Trigger Adapter -> InvocationContext + Command/Query
-> Mediator.Send(...) -> Pipeline Behaviors
   -> invalid contract: ValidationException -> Adapter-specific mapping
   -> valid contract: Handler -> ErrorOr<Response> -> Adapter-specific mapping
```

martinothamar/Mediator is the accepted execution backbone. Prefer its `ICommand<T>`, `IQuery<T>`, corresponding handler interfaces, and supported pipeline model. Do not introduce MediatR, a custom mediator, custom operation executor, or custom pipeline framework.

Current packages are `Mediator.SourceGenerator` and `Mediator.Abstractions` 3.1.0-rc.1. The architectural choice is ACCEPTED; this RC version is PROVISIONAL. Use Scoped lifetime and Eager caching. .NET 10 compilation, scoped mediator identity, scoped `AppDbContext` handler resolution, and Minimal API behavior with Eager caching are verified. Lazy caching produced an HTTP regression and must not be used.

Revisit the package version when Mediator 3.1 stable is released or when a relevant source-generator/caching fix affecting this RC becomes available.

### Application Execution Capability

Cross-cutting Command/Query mechanics belong to a narrowly named application-level Execution capability, not a generic Common/Shared/Utils area.

The Mediator pipeline is responsible for contract validation and, once the authorization model exists, authorization. Handler code must not repeat validator invocation, authorization boilerplate, Activity lifecycle, or mechanical logging.

Conceptual target:

```text
Execution/
└── Behaviors/
    └── ValidationBehavior.cs
```

`AuthorizationBehavior` is added only after the authorization decision contract and effective-actor model are designed. The production validation Execution foundation is Implemented; authorization remains Not Implemented.

Do not create an authorization behavior that silently allows all calls. Until effective-actor resolution and the authorization decision contract are designed, authorization remains an explicit unimplemented seam and externally exposed write paths must not claim full authorization enforcement.

### Validation Ownership

- FluentValidation is accepted for operation/input contract validation; it is not a business-rule engine.
- FluentValidation runs through a Mediator pipeline behavior for every entry point rather than being called manually by handlers.
- Prefer `FluentValidation.DependencyInjectionExtensions` assembly scanning; do not build custom validator discovery.
- Input shape rules such as required Name and maximum length belong to FluentValidation.
- State-dependent rules such as preventing creation under a Closed Venture belong to Ventures business logic.
- Actor permission belongs to authorization.
- Foreign keys, nullability, and check constraints protect database integrity.
- Invalid contracts cause `FluentValidation.ValidationException` in the generic validation behavior, and the handler must not run.
- Valid contracts proceed to the handler; expected business outcomes use `ErrorOr<T>`.

SUPERSEDED: FluentValidation failures are not converted to generic `ErrorOr<T>` inside the pipeline. Mediator 3.0.2 and 3.1.0-rc.1 do not register the nested-generic behavior required by that approach. Do not use per-command registrations, reflection, `dynamic`, or runtime type tricks to force it.

### Invocation and Observability

Use a minimal typed InvocationContext containing InvocationId, TriggerType, EffectiveActor, and IdempotencyKey only when required. Do not use a generic metadata dictionary/context bag.

- InvocationId identifies one execution attempt.
- TraceId represents the correlation/execution chain.
- IdempotencyKey remains stable across retry attempts for the same business intent.
- Correlation and causation should flow through the .NET Activity trace model where possible.
- Observability uses Activity/ActivitySource, OpenTelemetry, ILogger scopes, and metrics.
- Do not fill operations with mechanical start/end logging.
- Mediator 3.1.0-rc.1 provides built-in ActivitySource tracing and `messaging.process.duration` metrics. A temporary OpenTelemetry SDK spike successfully subscribed to both; do not duplicate these mechanics with a custom observability behavior.
- Verified attributes include `messaging.system`, `messaging.destination.name`, `messaging.operation.name`, `messaging.operation.type`, `messaging.mediator.message.kind`, and `error.type`.
- Preserve OpenTelemetry semantic-convention attributes. Put Creatoraven-specific business semantics, such as `creatoraven.error.code`, under `creatoraven.*`; never use `otel.*` for custom attributes.
- OpenTelemetry SDK/exporter integration is deferred until telemetry export is required.

The RC package remains a version risk until its revisit trigger occurs; this does not reopen the accepted Mediator architecture.

### Execution Decision Register

| ID | State | Topic / Current stance | Revisit When | Depends On |
|---|---|---|---|---|
| EXE-D01 | PROVISIONAL | Mediator 3.1.0-rc.1 with Scoped lifetime and Eager caching | Mediator 3.1 stable release or a relevant source-generator/caching fix | Mediator |
| EXE-D02 | DEFERRED | Production OpenTelemetry SDK/exporter/backend integration | First production telemetry export requirement | Operations environment |
| EXE-D03 | DEFERRED | Retry/idempotency infrastructure | First write operation with a retryable side effect or ambiguous commit outcome | Concrete operation |

### Operation Outcome, Retry, and Idempotency

- Expected handler outcomes use `ErrorOr<T>` and stable machine-readable codes such as `VENTURES.VENTURE_CLOSED`.
- Expected business categories include NotFound, Authorization, BusinessRuleViolation, and Conflict. Input-contract failure remains a FluentValidation exception outside the handler outcome.
- Operations do not produce HTTP status codes, ProblemDetails, or AI-specific instructions.
- HTTP maps outcomes to HTTP/ProblemDetails; AI/Agent maps them to structured tool failures; Automation/Event applies its own lifecycle and policy.
- Bugs, unexpected infrastructure faults, and cancellation remain exceptions rather than normal business outcomes.
- Business operations do not retry themselves. Retry belongs to trusted caller/runtime policy; an LLM is not retry authority.
- Do not perform blind write retries. Retry safety depends on idempotency and commit/outcome certainty.
- Idempotency is deferred until a real retryable side-effect use-case exists; do not add it to every operation preemptively.

### CreateContentProgram — Accepted Rules

- `VentureId` must not be empty. `Name` must not be null, empty, or whitespace and has a maximum length of 200. These are contract-validation rules.
- The Venture must exist. Draft, Active, and Paused Ventures allow Content Program creation; Closed Ventures do not.
- Paused may stop production, but it does not stop planning/configuration such as creating a Content Program.
- A new Content Program always starts as Draft; the Command does not accept Status.
- Trim Name before persistence and preserve the user's casing.
- A trimmed Content Program name is unique case-insensitively within its Venture, including Closed programs. The same name may exist in another Venture.
- The handler performs a duplicate pre-check and returns `VENTURES.CONTENT_PROGRAM_NAME_ALREADY_EXISTS` as Conflict.
- PostgreSQL must also enforce the invariant with a unique expression index on `(venture_id, lower(name))` to close the concurrency race.
- A race that violates this specific index maps to the same stable Conflict. Do not convert every `DbUpdateException` into a business error.
- Stable errors include `VENTURES.VENTURE_NOT_FOUND`, `VENTURES.VENTURE_CLOSED`, and `VENTURES.CONTENT_PROGRAM_NAME_ALREADY_EXISTS`.
- One `SaveChangesAsync` call supplies the required atomic write; no explicit transaction or repository abstraction is needed.
- The HTTP adapter returns 201 on success and maps expected outcomes to ASP.NET Core ProblemDetails: Validation 400, Authorization 403, NotFound 404, and Conflict/business conflict 409.

## 19. Development Memory Protocol

Decision state and implementation state are tracked separately.

- Decision State: ACCEPTED, PROVISIONAL, or DEFERRED.
- Review is separate; `Review: DUE` means the trigger occurred but does not change the decision.
- Implementation State: Not Implemented, Partially Implemented, or Implemented.

Every PROVISIONAL or DEFERRED decision records a stable ID, topic/current stance, concrete `Revisit When`, and `Depends On` when applicable. Do not use vague triggers such as “later” or “when needed.”

Before starting a module or use-case, agents must check relevant decision-register entries. When a revisit trigger occurs, the existing decision remains in force until explicit review; agents must not redesign it silently.

`PROJECT_CONTEXT.md` contains only accepted architecture, active provisional/deferred decisions, revisit triggers, dependencies, implementation checkpoint, current reviews, next step, and resume instructions. Do not add meeting history, lengthy rationale, or ordinary rejected alternatives. Separate module documents are not needed yet.

## 20. Ventures Decision Register

| ID | State | Topic / Current stance | Revisit When | Depends On |
|---|---|---|---|---|
| VEN-D01 | DEFERRED | Specialized creative context | First KidsWorld / Dino Adventures production flow design | Content production |
| VEN-D02 | PROVISIONAL | TargetChannels final representation; currently string collection | Distribution channel/account model design | Distribution |
| VEN-D03 | PROVISIONAL | Formats final representation; currently string collection | Content format/output model design | Content |
| VEN-D04 | PROVISIONAL | Audience representation; currently nullable descriptive text | Real age/language/region filtering or business rules | — |
| VEN-D05 | PROVISIONAL | ThematicScope representation; currently nullable descriptive text | Real use-case requires structured scope/taxonomy | Content / Research |
| VEN-D06 | DEFERRED | Lifecycle transition rules | First activate/pause/close feature design | — |
| VEN-D07 | DEFERRED | Delete/archive behavior | First delete/archive use-case and cross-module reference design | Content / Research / Distribution |
| VEN-D08 | ACCEPTED | ID-only ContentProgram -> Venture relationship; navigation is not needed for CreateContentProgram | Future feature demonstrates a concrete navigation-dependent query/change flow | — |
| VEN-D09 | DEFERRED | Final indexes | Real query workload/access patterns emerge | — |
| VEN-D10 | ACCEPTED | CreateContentProgram rules validated: Draft/Active/Paused allowed, Closed denied; initial Draft; normalized per-Venture unique Name | — | — |

## 21. Intentionally Not Designed Yet

- Research internal model.
- Content internal model.
- Distribution internal model.
- Authorization persistence and implementation details listed in the Authorization Decision Register.
- AI runtime and persistence model.
- Provider/model/prompt persistence.
- Embedding, chunk, and vector model.
- Workflow/automation infrastructure.
- Specialized creative-context implementation.
- Episode/story-continuity implementation.
- Delete/archive strategy.
- Lifecycle transition rules.
- Final indexes.
- Effective-actor resolution and authorization behavior.
- OpenTelemetry/Activity observability implementation.
- Retry/idempotency implementation and storage.

## Current Checkpoint

COMPLETED:

- Product purpose.
- Business module map.
- Supporting AI position.
- AI orchestration principle.
- Authentication/Authorization high-level principles.
- Ventures conceptual boundary.
- Venture model.
- Content Program model.
- Cross-venture validation.
- Persistence-aware modeling.
- EF Core/PostgreSQL architecture, including composition-root provider configuration.
- Cross-module FK principle.
- Ventures core v1 C# implementation and convention-focused quality refactor.
- Ventures EF Core/Npgsql mapping v1 and metadata verification.
- Naming-convention refactor.
- Module/vertical-feature repository organization.
- Ventures module registration entry point.
- Database documentation convention applied to Ventures mappings.
- Command/Query and martinothamar/Mediator execution direction.
- CreateContentProgram business rules, including status behavior and name uniqueness.
- VEN-D08 and VEN-D10 review.
- Command execution dependency/API compatibility spikes.
- Application Execution validation foundation.
- CreateContentProgram Command, CommandResponse, and CommandValidator contracts.
- Authentication/Authorization V1 architecture and decision register.
- Multi-project Modular Monolith physical architecture refactor.
- Host-driven EF configuration and multi-assembly validator composition.
- ProjectReference boundary verification and EF design-time tooling verification.
- Human authentication technical foundation: `ApplicationUser : IdentityUser<Guid>`, role-less `AppDbContext : IdentityUserContext<ApplicationUser, Guid>` on the `identity.*` schema, and `Creatoraven.Infrastructure.Authentication.AddCreatoravenAuthentication` (`AddIdentityCore<ApplicationUser>().AddEntityFrameworkStores<AppDbContext>().AddDefaultTokenProviders()`), composed only from `InfrastructureRegistration`; `Program.cs` is unchanged. No Identity Role/UserRole/RoleClaim entities are in the model.

Status snapshot:

- Ventures v1 model and persistence: ACCEPTED / Implemented.
- Operation runtime and Command/Query feature architecture: ACCEPTED / validation execution foundation Implemented; CreateContentProgram contracts exist but its Handler and Endpoint do not.
- martinothamar/Mediator architecture: ACCEPTED / production Scoped/Eager registration Implemented.
- Mediator 3.1.0-rc.1 version: PROVISIONAL (`EXE-D01`) / Scoped and Eager behavior verified; Lazy prohibited.
- FluentValidation architecture: ACCEPTED / assembly scanning and production ValidationBehavior Implemented.
- `ErrorOr<T>` business-outcome architecture: ACCEPTED / package installed, no handler implemented.
- Observability architecture: ACCEPTED / Mediator 3.1.0-rc.1 built-in tracing and metrics verified; production SDK/exporter/backend integration DEFERRED (`EXE-D02`).
- Authentication: ACCEPTED direction / Implemented for V1 scope. ASP.NET Core Identity + EF store on the `identity.*` schema, plus the built-in HTTP authentication transport (`AddIdentityApiEndpoints<ApplicationUser>().AddEntityFrameworkStores<AppDbContext>()`, `MapIdentityApi<ApplicationUser>()` under `/auth`, cookie login via `?useCookies=true`, thin logout adapter) — see Repository build state for exactly what was and was not verified by compilation in this session. The authentication migration remains Not Implemented (out of scope by explicit instruction). `ClaimsPrincipal` → Authorization Subject mapping remains Not Implemented.
- Authorization V1 architecture: ACCEPTED / Not Implemented; provisional/deferred details are tracked in the Authorization Decision Register and no allow-all substitute exists.
- Future Microsoft AI framework direction: ACCEPTED / Not Implemented.
- CreateContentProgram rules: ACCEPTED / Command, CommandResponse, and CommandValidator Implemented; Handler and Endpoint Not Implemented.
- Application-level Execution capability: ACCEPTED / validation foundation Implemented; AuthorizationBehavior Not Implemented.
- Retry/idempotency implementation: DEFERRED (`EXE-D03`).
- Physical architecture: ACCEPTED / Implemented with API host, Infrastructure, Contracts, and four business-module projects.
- Authentication ownership: `Creatoraven.Infrastructure.Authentication` / Implemented for V1 scope (`ApplicationUser`, `ApplicationUserConfiguration`, `ApplicationUserClaimConfiguration`, `ApplicationUserLoginConfiguration`, `ApplicationUserTokenConfiguration`, `AuthenticationRegistration.AddCreatoravenAuthentication`, `AuthenticationEndpoints.MapAuthenticationEndpoints`); no Identity business module exists.

Implemented files:

- `src/Creatoraven.Contracts/Creatoraven.Contracts.csproj`
- `src/Creatoraven.Infrastructure/Persistence/AppDbContext.cs`
- `src/Creatoraven.Infrastructure/Persistence/ModuleAssemblyCatalog.cs`
- `src/Creatoraven.Infrastructure/Execution/ExecutionRegistration.cs`
- `src/Creatoraven.Infrastructure/Execution/Behaviors/ValidationBehavior.cs`
- `src/Creatoraven.Infrastructure/Authentication/ApplicationUser.cs`
- `src/Creatoraven.Infrastructure/Authentication/ApplicationUserConfiguration.cs`
- `src/Creatoraven.Infrastructure/Authentication/ApplicationUserClaimConfiguration.cs`
- `src/Creatoraven.Infrastructure/Authentication/ApplicationUserLoginConfiguration.cs`
- `src/Creatoraven.Infrastructure/Authentication/ApplicationUserTokenConfiguration.cs`
- `src/Creatoraven.Infrastructure/Authentication/AuthenticationRegistration.cs`
- `src/Creatoraven.Infrastructure/Authentication/AuthenticationEndpoints.cs`
- `src/Creatoraven.Infrastructure/InfrastructureRegistration.cs`
- `src/Modules/Creatoraven.Modules.Ventures/`
- `src/Modules/Creatoraven.Modules.Research/ResearchModule.cs`
- `src/Modules/Creatoraven.Modules.Content/ContentModule.cs`
- `src/Modules/Creatoraven.Modules.Distribution/DistributionModule.cs`
- `src/Creatoraven.Api/CreatoravenModuleAssemblies.cs`
- `src/Creatoraven.Api/AppDbContextFactory.cs`
- `src/Creatoraven.Api/Program.cs`
- `src/Creatoraven.Api/Creatoraven.Api.csproj`

Repository build state as of the last locally-run build (Ventures/Execution scope): clean, `dotnet build Creatoraven.slnx` succeeded with 0 warnings and 0 errors, and `dotnet ef dbcontext info` resolved the Infrastructure-owned DbContext. That run predates the Authentication foundation and HTTP transport changes.

Both Authentication tasks were authored in a session where NuGet restore (nuget.org and known mirrors) was blocked by egress policy in every available execution environment, so `dotnet restore`/`dotnet build` against this repository's actual project files (real Npgsql/EF Core/Identity.EntityFrameworkCore/Mediator/FluentValidation/ErrorOr packages) could not be run. As a substitute, the session installed the real .NET 10.0.111 SDK / ASP.NET Core 10.0.11 shared framework locally (`apt install dotnet-sdk-10.0`, reachable via `archive.ubuntu.com`, unlike nuget.org) and verified the shared-framework-only surface directly against it (no NuGet packages involved, since `Microsoft.AspNetCore.Identity.dll` — including `AddIdentityCore`, `AddIdentityApiEndpoints`, `MapIdentityApi`, `IdentityUser<Guid>`, `UserManager<TUser>`, `SignInManager<TUser>`, `IPasswordHasher<TUser>` — ships in `Microsoft.AspNetCore.App` itself). Verified by compiling and running real throwaway programs, including a full Kestrel end-to-end HTTP run with a hand-written in-memory `IUserStore`/`IUserEmailStore`/`IUserPasswordStore`/`IUserSecurityStampStore` standing in for the EF store:
- `AddIdentityApiEndpoints<TUser>()` already registers `SignInManager<TUser>`, default token providers (Default/Email/Phone/Authenticator), and three schemes (`Identity.Bearer`, `Identity.Application` cookie, composite default `Identity.BearerAndApplication`) — confirmed by listing `IAuthenticationSchemeProvider`; chaining `.AddDefaultTokenProviders()`/`.AddSignInManager()` again would be redundant and is not done.
- `MapIdentityApi<ApplicationUser>()` under `/auth` maps exactly: `POST register`, `POST login` (query `useCookies`/`useSessionCookies`), `POST refresh`, `GET confirmEmail`, `POST resendConfirmationEmail`, `POST forgotPassword`, `POST resetPassword`, `POST manage/2fa` (`[Authorize]`), `GET`/`POST manage/info` (`[Authorize]`) — confirmed by enumerating the real `RouteEndpoint`/`MethodInfo` metadata. There is no built-in logout endpoint.
- Full HTTP flow over real Kestrel confirmed: `POST /auth/register` → 200; `POST /auth/login?useCookies=true` → 200 + `Set-Cookie: .AspNetCore.Identity.Application=...; expires=...; path=/; samesite=lax; httponly` (no `secure` flag over plain HTTP, as expected from the framework's `SecurePolicy=SameAsRequest` default — it appears automatically once served over HTTPS); an `[Authorize]`-protected endpoint returns `IsAuthenticated=true` when called with that cookie; the same endpoint returns `401 Unauthorized` (never a redirect) when called with no cookie, because the composite default scheme's challenge behaves like the bearer scheme — no `LoginPath`/redirect-suppression configuration was needed. `POST /auth/logout` (the added `SignInManager.SignOutAsync()` adapter) returns 200, and the same previously-valid cookie then gets `401` on the next request.
- `services.AddAuthorization()` is genuinely required (confirmed by removing it: `IAuthorizationService` fails to resolve) for the `[Authorize]`-protected `manage/*` and `/auth/logout` endpoints; this is the only authorization-adjacent service added, and it is not used for any Creatoraven business policy.
- ASP.NET Core's Data Protection services were confirmed to auto-register (log line `"User profile is available. Using ... as key repository"`) without an explicit `AddDataProtection()` call, which the token providers and cookie protection rely on.
- One real gap this testing found and fixed: `IdentityUser<Guid>.Id` defaults to `Guid.Empty` unless something assigns it before `CreateAsync` — confirmed directly (the in-memory store test showed `nameIdentifier: "00000000-0000-0000-0000-000000000000"` for a registered user). `ApplicationUser` now sets `Id = Guid.NewGuid()` in its constructor (the standard Microsoft-documented pattern for `IdentityUser<Guid>`), removing any reliance on EF Core's client-side Guid-key-generation convention, which itself was not verified by compilation in this session.

What remains unverified by compilation in this session: the EF-Core-dependent surface specific to this repository (`AppDbContext : IdentityUserContext<ApplicationUser, Guid>`, `.AddEntityFrameworkStores<AppDbContext>()`, the `identity.*` table/schema mapping, and the full multi-project `Creatoraven.slnx` build with Npgsql/Mediator/FluentValidation/ErrorOr). The `Microsoft.AspNetCore.Identity.EntityFrameworkCore` NuGet version pin (`10.0.11`) is corroborated — not just guessed — by the fact that the actually-installed ASP.NET Core 10 runtime in this session is exactly `10.0.11`, matching the already-pinned `Microsoft.AspNetCore.OpenApi` version in this repo (same release train), but it was still not restore-verified against the live feed. The user must run a real `dotnet build Creatoraven.slnx` (and `dotnet ef dbcontext info`) locally before trusting a "0 warnings / 0 errors" claim for the current tree, and should confirm on first real registration that `identity.users.id` is a random non-empty Guid (the constructor fix above should guarantee this regardless of EF's own convention). No migration was created, per both tasks' explicit scope.

Current technical debt: `CreateContentProgramCommand` has a local `MSG0005` suppression because its Handler is intentionally not implemented. Since the outermost API source generator reports the external message diagnostic, `Creatoraven.Api.csproj` also suppresses only `MSG0005`. Remove both temporary suppressions when the real Handler exists. Handler, Endpoint, and Request remain Not Implemented. Business authorization remains Not Implemented. No migration or database update was created. The `Microsoft.AspNetCore.Identity.EntityFrameworkCore` package version (`10.0.11`) is corroborated by the installed ASP.NET Core 10.0.11 runtime (see Repository build state) but still needs a real local `dotnet restore` to fully confirm. `Identity.Application` cookie `SameSite=Lax` is the untouched framework default and is PROVISIONAL (`AUTH-P10`) pending the Next.js deployment topology decision. `ClaimsPrincipal` → Authorization Subject mapping, CORS, and any business-facing `[Authorize]`d endpoint remain Not Implemented.

## Current Open Decisions

- Research internal model.
- Content internal model.
- Distribution internal model.
- Episode-to-episode continuity.
- AI persistence/runtime model.
- Embedding, chunk, and pgvector model.
- Workflow/automation infrastructure.
- Authorization provisional/deferred items in the Authorization Decision Register.

Authorization and Ventures provisional/deferred decisions are maintained in their respective Decision Registers.

## Next Step

NEXT TASK: Minimum invocation identity context — authenticated `ClaimsPrincipal` access and current User Authorization Subject resolution only (Minimum Implementation Order step 2).

The human authentication technical foundation and its built-in HTTP transport (`AUTH-P09`) are both now Implemented, so this is no longer a choice between the two — it is simply the next undone step in the documented Minimum Implementation Order. A real authenticated `ClaimsPrincipal` is now obtainable end-to-end (`Identity.Application` cookie or `Identity.Bearer` token, verified), which is exactly what this step needs to resolve into a minimum "current User" Authorization Subject.

Do not implement Role, Permission, Boundary, RoleAssignment, Team, or `AuthorizationBehavior` in that task — only `ClaimsPrincipal` access and current User Subject resolution, per the existing Minimum Implementation Order. Do not resume CreateContentProgram in that task.

Do not start Research yet.

## Resume Instruction

Read `AGENTS.md` or `CLAUDE.md` and `PROJECT_CONTEXT.md` first.

Inspect the existing implementation.

Resume from Current Checkpoint and Next Step.

Check relevant decision-register entries and revisit triggers before designing a module or feature.

Do not ask the user to restate already documented architecture decisions.

Do not silently redesign accepted work.

If a documented decision conflicts with the existing code, explain the conflict before changing anything.

Continue incrementally from the documented next step.
