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

## 4. Workflow / Automation Distinction

- **AI Capability:** Performs technical AI operations.
- **Use-case AI Orchestration:** Coordinates the AI steps required by one business use-case.
- **Business Workflow:** Coordinates multiple business operations.
- **Automation:** Determines when, or from which trigger, a workflow or use-case runs.

Their detailed infrastructure models have not been designed.

## 5. Authentication / Authorization Principles

ASP.NET Core Identity will be used for identity and authentication.

- Authentication: “Who is this?”
- Authorization: “May this actor perform this action on this resource?”
- Business invariant: “Even if authorized, is this action currently valid for the business?”

Business authorization will not be tightly coupled to the Identity role/claim model.

High-level authorization model:

```text
Subject / Effective Actor
+ Action / Permission
+ Resource
+ Scope / Boundary
-> Allow / Deny
```

A role is a permission group; it is not the permission itself. Module boundaries and authorization boundaries are different concepts.

AI/LLM is not an authority. Every real business action must pass backend authorization using a backend-determined effective actor. A future actor may be an authenticated user, delegated automation, or a service/system identity. The final authorization model is not designed.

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
- Minimal API
- Single deployable application
- Single PostgreSQL database
- No tactical DDD patterns
- No MediatR
- No Clean Architecture ceremony
- No microservices
- No generic repository
- No premature abstraction

Later AI/search needs may use pgvector, embeddings, PostgreSQL full-text search, hybrid search, `jsonb`, and native PostgreSQL arrays. These capabilities are used only when a real owning-module need exists.

## 12. Persistence Architecture

- One PostgreSQL database.
- One `CreatoravenDbContext`.
- One migration sequence, EF model snapshot, and migration history.
- Module-based PostgreSQL schemas: `ventures.*`, `research.*`, `content.*`, and `distribution.*`.
- Relational identifiers use a project-wide snake_case naming convention; explicit database names are reserved for intentional deviations.
- `CreatoravenDbContext` is a technical composition point, not a business module.
- Database provider and naming-convention options are configured in the application composition root; `CreatoravenDbContext` only composes the EF model.
- EF configuration ownership remains with the relevant module.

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

## 14. LifecycleStatus Persistence

Use a CLR `LifecycleStatus` enum. Persist it as text with a database validity constraint. Do not create a PostgreSQL native enum.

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

## 17. Repository Organization

Accepted principles:

- Organize by business module first and vertical feature inside each module.
- Keep files that change together close together.
- Do not introduce a default Domain/Application/Infrastructure folder split.
- Keep module-owned models and EF configurations together.
- Keep feature-specific files in the corresponding feature folder and create only the files the use-case needs.
- Each module exposes a module-level DI registration extension.
- Shared application-level composition, such as `CreatoravenDbContext`, may remain outside business modules.
- Add folders and abstractions only after a demonstrated need.

Current Ventures structure:

```text
Modules/Ventures/
├── Venture.cs
├── VentureConfiguration.cs
├── ContentProgram.cs
├── ContentProgramConfiguration.cs
├── LifecycleStatus.cs
└── VenturesModule.cs

Persistence/
└── CreatoravenDbContext.cs
```

## 18. Intentionally Not Designed Yet

- Research internal model.
- Content internal model.
- Distribution internal model.
- Final authorization domain model and permission catalogue.
- AI runtime and persistence model.
- Provider/model/prompt persistence.
- Embedding, chunk, and vector model.
- Workflow/automation infrastructure.
- Specialized creative-context implementation.
- Episode/story-continuity implementation.
- Delete/archive strategy.
- Lifecycle transition rules.
- Final indexes.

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

Implemented files:

- `src/Creatoraven.Api/Modules/Ventures/Venture.cs`
- `src/Creatoraven.Api/Modules/Ventures/VentureConfiguration.cs`
- `src/Creatoraven.Api/Modules/Ventures/ContentProgram.cs`
- `src/Creatoraven.Api/Modules/Ventures/ContentProgramConfiguration.cs`
- `src/Creatoraven.Api/Modules/Ventures/LifecycleStatus.cs`
- `src/Creatoraven.Api/Modules/Ventures/VenturesModule.cs`
- `src/Creatoraven.Api/Persistence/CreatoravenDbContext.cs`
- `src/Creatoraven.Api/Program.cs`
- `src/Creatoraven.Api/Creatoraven.Api.csproj`

Validation: `dotnet build Creatoraven.slnx` succeeded with 0 warnings and 0 errors. EF model metadata verification confirmed snake_case names, native `text[]` collections, text lifecycle status, the required Content Program -> Venture foreign key, and `Restrict` delete behavior. No migration or database update was created.

## Current Open Decisions

- Research internal model.
- Content internal model.
- Distribution internal model.
- Specialized creative context.
- Recurring characters, world, and voice implementation.
- Episode-to-episode continuity.
- Lifecycle transition rules.
- Delete/archive behavior.
- Final indexes.
- Future structure of Audience.
- Future structure of Thematic Scope.
- AI persistence/runtime model.
- Embedding, chunk, and pgvector model.
- Workflow/automation infrastructure.
- Final authorization model.

## Next Step

NEXT BUSINESS MODULE: Research

For the next session:

1. Read `PROJECT_CONTEXT.md`.
2. Quickly inspect the repository and existing Ventures implementation.
3. Do not redesign accepted Ventures work.
4. Start Research module conceptual design.
5. Begin with real Creatoraven Research scenarios.
6. Establish Research ownership and lifecycle.
7. Perform a Research completeness check.
8. Continue to persistence-aware modeling only afterward.
9. Implement only after the conceptual model is approved.

Do not skip directly to Research implementation.

## Resume Instruction

Read `AGENTS.md` or `CLAUDE.md` and `PROJECT_CONTEXT.md` first.

Inspect the existing implementation.

Resume from Current Checkpoint and Next Step.

Do not ask the user to restate already documented architecture decisions.

Do not silently redesign accepted work.

If a documented decision conflicts with the existing code, explain the conflict before changing anything.

Continue incrementally from the documented next step.
