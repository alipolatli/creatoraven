# Agent Entry

- Before architecture, domain, or implementation work, read `PROJECT_CONTEXT.md`.
- Treat accepted decisions as binding unless the user explicitly changes them.
- Read Current Checkpoint and Next Step before making changes.
- Do not redesign completed work silently.
- If a previous decision appears wrong, explain the conflict before changing it.
- Organize code by business module and vertical feature, not technical layers; keep files that change together close together.
- A feature owns only the endpoint/request/response/validator/handler/query files it actually needs.
- Do not create Domain/Application/Infrastructure folders without an explicit demonstrated need.
- Keep module-owned EF configuration beside the module model it configures; each module exposes its own DI registration extension.
- Do not generate uniform feature-file templates when a use-case does not need them.
- Follow the database documentation conventions defined in `PROJECT_CONTEXT.md`.
- In short lambdas use `x =>`, `(x, y) =>`, or `(x, y, z) =>`; use descriptive parameter names when complexity requires them.
- Work incrementally and stop at the requested scope.
