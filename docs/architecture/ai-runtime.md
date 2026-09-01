# AI Runtime Architecture

Read this document only for AI runtime, LLM, embeddings, agents/tools, model routing, AI execution, or semantic-memory work. Global context and checkpoint remain in [`PROJECT_CONTEXT.md`](../../PROJECT_CONTEXT.md).

## Ownership

AI is a horizontal technical capability, not a business module.

Business modules such as Ventures, Research, Content, and Distribution own:

- why AI is used and the business meaning of the use case;
- workflow placement and business input/output expectations;
- module-specific tools, rules, and acceptance criteria.

AI Infrastructure owns:

- provider/model connectivity and invocation mechanics;
- local/cloud provider adapters and configuration resolution;
- model routing, retries, timeouts, execution recording, and telemetry;
- embedding-generation mechanics.

Business modules know **what** AI work is required. AI Infrastructure knows **how** to execute it. Provider-specific types must not leak into modules.

Local-first production is preferred. Cloud models may be candidates or fallbacks.

## AI Use Cases and Execution Objectives

An **AI Use Case** is a reusable semantic AI task, for example:

- `research.query.generate`
- `research.source.extract`
- `research.finding.verify`
- `research.gap.detect`
- `content.script.generate`

An **Execution Objective** is the runtime-specific business objective, for example: “Extract evidence-backed findings from Source S81 for ResearchRun R45.” These concepts must not be conflated.

The accepted direction is hybrid:

- Core product AI-use-case keys may be stable and code-known.
- Runtime prompt, model, parameters, routing, and revisions may be dynamic/versioned.
- Experimental AI use cases may later be created through administration/configuration.
- Creating a dynamic AI use case does not automatically change business workflow topology.
- Business workflow topology remains code-owned for now.
- Do not build a generic workflow designer, CMS, or orchestration platform.

An AI Use Case is not equivalent to a Permission. Permission is a security contract; AI Use Case has runtime-configurable execution behavior.

## Control Plane Direction

Current conceptual vocabulary:

- `AiUseCase`
- `AiUseCaseRevision`
- `AiModelDeployment`
- `AiRoutingPolicy`
- `AiModelEvaluation`

These names express architecture concepts; they do not require immediate entities or tables.

One AI Use Case may have multiple candidate models/deployments. Deterministic constraints/scoring should come first. Routing may consider:

- required capabilities and context length;
- structured output and tool calling;
- locality/privacy and health/availability;
- historical quality, latency, and cost.

AI-assisted routing may come later, but backend policy remains authority.

## Execution Plane Direction

Current conceptual vocabulary:

```text
AiExecution
-> AiStep
-> AiInvocation
-> retry/continuation AiInvocation
-> AiToolExecution
```

- **AiExecution:** root AI-backed execution/objective.
- **AiStep:** logical unit of AI work.
- **AiInvocation:** one physical inference/model call.
- **AiToolExecution:** one backend tool execution requested during AI processing.

One step may require multiple invocations because validation or output schema failed, quality was insufficient, a retry/fallback occurred, or a tool result caused another model turn. One execution may use multiple AI Use Cases and models.

Exact persistence and lifecycle schemas are not finalized.

## Provenance and Correlation

Creatoraven requires durable AI lineage.

PostgreSQL stores durable execution relationships, statuses, provenance, and configuration/model references. Possible vocabulary includes `ExecutionId`, `StepId`, `ParentStepId`, `InvocationId`, `ContinuationOfInvocationId`, `AttemptNumber`, and `CausationId`; exact columns are not frozen.

OpenTelemetry supplies `TraceId`/`SpanId`, latency, provider-call telemetry, token usage, and operational errors. It is not the durable business-provenance store.

## Storage

Accepted direction:

- **PostgreSQL:** metadata, relationships, durable provenance, and configuration references.
- **MinIO:** large/raw LLM requests and responses, large tool payloads, source snapshots, and generated AI artifacts.
- **OpenTelemetry:** operational traces and metrics.

Do not store large raw LLM payloads in PostgreSQL without a specific reason.

## Semantic Memory

PostgreSQL + pgvector is the accepted direction.

Conceptual vocabulary:

- `EmbeddingSpace`
- `SemanticIndexItem`

An EmbeddingSpace must be model/version/dimension aware. Semantic indexes are derived and rebuildable; they are not transactional business truth.

Expected uses include Research source chunks/findings/opportunities, Content scripts/revisions/episodes, long-running series continuity retrieval, and Venture/context knowledge.

Semantic memory does not replace structured canonical state. For Dino Adventures, structured continuity stores canonical facts/state while vector search retrieves semantically related historical material.

## Framework Direction

Prefer `Microsoft.Extensions.AI` for provider-independent model and embedding primitives when the first concrete use case requires them.

Microsoft Agent Framework may be introduced for genuinely agentic reasoning, tool use, or iterative workflows. Neither framework owns Creatoraven's business model, workflow authority, authorization, or invariants. Do not add either merely because it is planned.

An Agent or LLM proposes actions and requests constrained tools; backend authorization, business invariants, and execution policy remain authoritative.

## Deferred Decisions

The following are explicitly **NOT FINAL**:

- exact AI persistence schema;
- exact `AiUseCase` and `AiUseCaseRevision` schemas;
- prompt-revision representation;
- routing persistence and model evaluation/scoring models;
- exact `AiStep` lifecycle and lineage columns;
- admin AI-management UI and AI-generated-use-case promotion;
- AI-assisted routing;
- generic workflow composition;
- exact semantic-index schema and index strategy.

## Next Concrete Derivation Point

Do not implement the whole AI runtime first. Design the Research module and its first real workflow, then derive concrete AI Use Cases, SearXNG/search integration, source provenance, semantic-memory needs, and the smallest required execution/control-plane pieces.

After Research has real operations, revisit autonomous triggers, Workload invocation, `Microsoft.Extensions.AI`, Microsoft Agent Framework/tool calling, and authorization composition.
