# Creatoraven Project Context

This is the lightweight project resume and global architecture source of truth. Code is the primary source of truth for implementation state. Topic documents are routed at the end; do not read them for unrelated work.

## Product Purpose

Creatoraven is an owner-operated, AI-supported, feedback-driven, largely autonomous content operating system—not a SaaS product or a simple content generator.

```text
Venture -> Research -> Content Program strategy -> Content production
-> Distribution -> Performance / Revenue -> AI evaluation
-> strategy adaptation -> repeat
```

Active Ventures should continuously discover opportunities, research, produce and distribute content, measure outcomes, and adapt future work without requiring a new human prompt for every task.

## Business Module Map

The accepted top-level business modules are:

- **Ventures:** Venture, Content Program, and long-term program strategy.
- **Research:** continuous research, sources/evidence, findings, and opportunities.
- **Content:** concrete content planning and production lifecycle.
- **Distribution:** channel/account, publication lifecycle, publication performance, and realized monetization.

AI, Agent, Automation, Workflow, Strategy, Performance, Monetization, and Optimization are not additional business modules. AI is a horizontal technical capability. Performance and realized monetization currently belong to Distribution.

Research always has a Venture context. The accepted scope direction is required `VentureId` and optional `ContentProgramId`; do not introduce generic `ScopeType` / `ScopeId`. The Research model is intentionally not designed yet.

## Core Architecture Constraints

- Multi-project Modular Monolith; one deployable ASP.NET Core application and one PostgreSQL database.
- Business-module ownership and compile-time project boundaries are deliberate; this is not microservices.
- Business modules use business-concept locality with vertical feature slices. Files that change together stay together.
- Do not create global Entities/Models/Configurations/Handlers/Services/Common folders or Domain/Application/Infrastructure layers inside business modules.
- The API is only host and composition root. Feature endpoints and transport contracts stay beside the owning module feature.
- Infrastructure owns application-wide technical capabilities, not business semantics.
- Contracts contains only demonstrated cross-module interfaces or integration events; it is not a shared dumping ground.
- No tactical DDD ceremony, Clean Architecture ceremony, generic repository, UnitOfWork wrapper, custom mediator, or speculative framework.
- Prefer mature, maintained, production-proven libraries over custom solved infrastructure when a concrete need exists.
- Accepted decisions are not silently redesigned. A code mismatch is reported and resolved explicitly.

## Technical Stack

- .NET 10, ASP.NET Core Minimal API
- EF Core 10, Npgsql 10, PostgreSQL
- `EFCore.NamingConventions`
- martinothamar/Mediator, FluentValidation, ErrorOr
- ASP.NET Core Identity Core and JWT Bearer authentication
- OpenTelemetry-compatible `Activity`/metrics direction

Mediator 3.1.0-rc.1 is currently used with Scoped lifetime and Eager caching. The architecture choice is accepted; the RC version is **PROVISIONAL** until a suitable stable release is available. Lazy caching is not used because its spike showed an HTTP regression.

## Projects and Dependency Rules

```text
Creatoraven.Api -> Infrastructure + all business modules
Creatoraven.Modules.* -> Infrastructure + Contracts
Creatoraven.Infrastructure -> no business module
Creatoraven.Contracts -> no Infrastructure implementation or business module
Module A -X-> Module B
```

- `Creatoraven.Api` composes configuration, DI, middleware, module registrations, and endpoint mappings.
- `Creatoraven.Infrastructure` owns Persistence, Execution, Authentication, and technical authorization foundations.
- Module-owned data is accessed through the single concrete `AppDbContext` and `Set<T>()`; project references prevent direct access to another module's entity types.
- Synchronous cross-module communication uses a narrow Contracts interface only when a real consumer exists.
- Asynchronous cross-module communication will use integration-event contracts; technical delivery/outbox belongs to Infrastructure when required.

## Persistence Conventions

- One `AppDbContext`, one migration sequence, and one EF model snapshot.
- Schemas: `identity.*`, `ventures.*`, `research.*`, `content.*`, and `distribution.*` according to ownership.
- Module entities and `IEntityTypeConfiguration<T>` stay together in the owning module.
- The API supplies module assemblies; `AppDbContext` composes mappings with `ApplyConfigurationsFromAssembly(...)`. Infrastructure does not reference business modules.
- Provider and `UseSnakeCaseNamingConvention()` configuration live in Infrastructure registration, not `AppDbContext`.
- Explicit `HasColumnName`/`HasColumnType` is reserved for real deviations from conventions/provider mapping.
- Application code supplies persisted identifiers; configure them with `ValueGeneratedNever()`. PostgreSQL must not generate IDs.
- Persist lifecycle enums as text. Use native arrays for small homogeneous parent-owned atomic collections when Npgsql maps them naturally.
- Every persisted business property has a concise English `HasComment(...)` describing business meaning, including IDs and foreign keys.
- Use explicit safe delete behavior for relationships; do not assume cascade across module boundaries. ContentProgram -> Venture currently uses `Restrict`.
- Use `TagWith` for important EF queries; compose tags from `nameof(type)` and `nameof(method)`.
- Persist object-storage references with the provider-neutral `Infrastructure.Storage.FileReference` value object; do not store MinIO URLs or credentials in business entities.
- Cross-module relationships use IDs and real database foreign keys when integrity requires them, without cross-module EF navigations by default.
- No migration currently exists.

## Operation and Runtime Principles

- Each business action has one trigger-independent authoritative Command or Query handler.
- HTTP, AI Tool, Agent, Automation, Event, and Internal adapters map their protocol into the same operation; adapters do not own business logic or persistence.
- Use explicit `Command`/`Query`, `CommandHandler`/`QueryHandler`, and response naming. Create validators and adapters only when required.
- martinothamar/Mediator is the execution backbone; do not introduce MediatR or custom request/mediator abstractions.
- Pipeline order is contract validation, future authorization, then handler. FluentValidation is contract validation, not a business-rule engine.
- Invalid contracts throw `FluentValidation.ValidationException`; expected handler business outcomes use `ErrorOr<T>`. Unexpected faults and cancellation remain exceptions.
- Operations do not produce HTTP status codes, ProblemDetails, or AI-specific instructions; adapters map outcomes.
- Business operations do not retry themselves. Retry/idempotency infrastructure is deferred until a real side-effect use case has ambiguous outcome or safe retry requirements.
- Mediator supplies mechanical tracing/metrics. Do not duplicate it with handler logging or a custom observability behavior.
- `InvocationContext` carries trigger and nullable runtime authorization subject without a generic metadata bag. Security details live in the authorization topic document.

## Supporting AI Position

Business modules own **why** AI is used, workflow placement, business inputs/outputs, tools, and acceptance rules. AI Infrastructure owns **how** model/embedding execution is performed, routed, observed, and recorded. Provider types must not leak into modules.

Local-first production is preferred; cloud models may be candidates or fallbacks. Do not implement a generic AI runtime before the first Research workflow establishes concrete needs.

Detailed accepted direction and deferred vocabulary: [`docs/architecture/ai-runtime.md`](docs/architecture/ai-runtime.md).

## Authorization Position

Authentication and invocation-subject foundations exist, but business authorization work is **parked**. ASP.NET Core Authorization remains the preferred engine; business permissions and boundaries remain module-owned. No production write path should be represented as fully protected until authorization work resumes.

Detailed subject, boundary, role/permission, and deferred composition decisions: [`docs/architecture/authorization.md`](docs/architecture/authorization.md).

## Ventures Accepted Model

A **Venture** is an independently optimizable content business organized around a coherent audience/market and monetization purpose. It is an economic optimization boundary, not a topic, platform, channel, or organizational container. YouTube, TikTok, and websites are Distribution concerns.

A **Content Program** is the persistent AI-supported production strategy repeatedly operated inside a Venture. It is not concrete content: Dino Adventures may be a Content Program; its episodes belong to Content.

- Venture owns shared purpose, audience, positioning, thematic scope, common content rules, target-channel direction, monetization goals, and lifecycle.
- Content Program owns its purpose, audience, editorial direction, tone, thematic scope, rules, formats, target-channel direction, and lifecycle inside one Venture.
- Lifecycle states are Draft, Active, Paused, and Closed; transition rules are not finalized.
- Specialized recurring-character/world/voice/visual context remains a future Ventures concern derived from a real production flow. Episode-to-episode story state belongs to Content.
- ContentProgram -> Venture remains an ID-only required relationship; no navigation is currently needed.

CreateContentProgram currently has only Command, response, and validator contracts. Accepted rules for its future handler: Venture must exist; Draft/Active/Paused permit creation and Closed denies it; new programs start Draft; Name is trimmed, casing-preserving, and unique case-insensitively per Venture, including Closed programs. Application pre-check and a PostgreSQL uniqueness guarantee are both required when implemented.

## Active Provisional and Deferred Decisions

| ID | State | Decision | Revisit when |
|---|---|---|---|
| EXE-D01 | PROVISIONAL | Mediator 3.1.0-rc.1, Scoped and Eager | Suitable Mediator 3.1 stable release or relevant RC fix |
| VEN-D01 | DEFERRED | Specialized creative context model | First Kids/Dino production workflow design |
| VEN-D02 | PROVISIONAL | TargetChannels is currently a string collection | Distribution channel/account model design |
| VEN-D03 | PROVISIONAL | Formats is currently a string collection | Content format/output model design |
| VEN-D04 | PROVISIONAL | Audience is currently descriptive text | Real age/language/region filtering or rules |
| VEN-D05 | PROVISIONAL | ThematicScope is currently descriptive text | Research/Content needs a structured taxonomy |
| VEN-D06 | DEFERRED | Lifecycle transitions and delete/archive behavior | First corresponding operation and cross-module references |
| VEN-D09 | DEFERRED | Final indexes | Real query workloads and access patterns |

Authorization-specific and AI-runtime-specific deferred decisions live only in their topic documents.

## Current Checkpoint

Implemented in current code:

- Multi-project physical Modular Monolith, project-reference boundaries, host-driven EF/module composition.
- Ventures entities/configurations and the CreateContentProgram Command, response, and validator. No handler or endpoint exists.
- Application Execution registration, multi-assembly FluentValidation discovery, and `ValidationBehavior`.
- Scoped/Eager Mediator registration with built-in tracing and metrics enabled.
- Role-less Identity Core persistence/runtime, JWT Bearer authentication, and minimal `POST /api/v1/auth/login`.
- Persistent User/Workload authorization-subject EF foundation and HTTP `InvocationContext` subject resolution.

Not implemented or parked:

- Research, Content, and Distribution domain models beyond module registration markers.
- Trusted User/Workload provisioning, refresh/recovery/confirmation/2FA flows, and non-HTTP Workload resolution.
- Business roles, permissions, assignments, authorization evaluation, and `AuthorizationBehavior`.
- CreateContentProgram handler/request/endpoint and its database uniqueness guarantee.
- AI runtime, semantic memory, SearXNG integration, MinIO integration, and production OpenTelemetry export.
- Migrations and database update.

Code currently contains a temporary `MSG0005` suppression because CreateContentProgram has no handler; remove it when the handler is implemented.

Known architecture/code mismatch: the accepted project-wide ID convention requires explicit `ValueGeneratedNever()`, but the current Venture and ContentProgram configurations do not yet declare it. Preserve the accepted rule and correct those mappings only in a scoped future persistence/feature task.

## Next Step

**Design the Research module and its first real Research workflow.**

Derive the Research domain concepts, concrete AI use cases, SearXNG/search integration needs, source provenance, and semantic-memory requirements from that workflow. Do not implement the whole AI runtime first.

After Research has real operations, revisit autonomous triggers, Workload invocation, Microsoft.Extensions.AI, Microsoft Agent Framework/tool calling, and authorization composition.

## Resume and Documentation Routing

1. Read this file, then inspect the relevant code and current git state.
2. For authentication/authorization/subjects/permissions/invocation security, also read [`docs/architecture/authorization.md`](docs/architecture/authorization.md).
3. For AI runtime/LLMs/embeddings/agents/tools/model routing, also read [`docs/architecture/ai-runtime.md`](docs/architecture/ai-runtime.md).
4. Ordinary module work does not automatically require either topic document.
5. Check relevant active decisions and revisit triggers; do not silently redesign accepted work.

Documentation changes only when one of these materially changes:

1. accepted architecture;
2. a provisional/deferred architecture decision;
3. an important implementation checkpoint;
4. the next step or a revisit trigger.

Routine implementation details belong to code and git history, not project documentation.
