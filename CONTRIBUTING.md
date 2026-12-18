# Contribution and Engineering Standards

## Quality bar
- Use clear naming and small, cohesive components.
- Keep business rules out of controllers and infrastructure concerns out of domain logic.
- Validate input at boundaries.
- Use cancellation tokens for asynchronous I/O.
- Prefer structured logging; never log secrets or sensitive personal data.
- Add tests for business rules, edge cases and failure paths.
- Document operational requirements and known limitations.

## Pull request checklist
- [ ] Problem and intended behavior are clear.
- [ ] Tests added or updated.
- [ ] Build and tests pass locally.
- [ ] Security and data privacy considered.
- [ ] Observability and failure behavior considered.
- [ ] Documentation updated.
- [ ] No secrets, client code, proprietary diagrams or production data included.

## Sample data
Use synthetic data only. Do not commit credentials, connection strings containing secrets, customer identifiers, internal URLs, or employer-owned source code.
