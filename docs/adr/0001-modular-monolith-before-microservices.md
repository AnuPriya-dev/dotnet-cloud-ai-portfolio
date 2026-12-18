# ADR 0001: Start with explicit modules before splitting services

- Status: Accepted as a default decision principle
- Date: 2026-12-18

## Context
Microservices introduce independent deployment and scaling, but also network failure, distributed data ownership, observability and operational overhead.

## Decision
Begin with cohesive modules and explicit contracts. Extract a service when independent scaling, ownership, deployment cadence, isolation or resilience justifies the additional operational cost.

## Consequences
- Lower initial operational complexity.
- Clear module boundaries make later extraction more deliberate.
- Requires discipline to prevent modules becoming tightly coupled.
