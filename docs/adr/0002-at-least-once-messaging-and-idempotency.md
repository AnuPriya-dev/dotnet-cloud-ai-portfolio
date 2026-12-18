# ADR 0002: Design message consumers for at-least-once delivery

- Status: Accepted as a default decision principle
- Date: 2026-12-18

## Context
Broker and consumer failures can cause messages to be delivered again. Assuming exactly-once business effects across independent systems is unsafe.

## Decision
Use stable event IDs, idempotent consumers, bounded retries, dead-letter handling and operational replay procedures.

## Consequences
- Duplicate delivery does not duplicate business effects when idempotency is correctly implemented.
- Consumers need durable deduplication or naturally idempotent operations.
- Replay and retention policies must be documented.
