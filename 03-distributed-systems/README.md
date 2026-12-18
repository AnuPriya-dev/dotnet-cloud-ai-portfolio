# 03 — Distributed Systems

This section should show that you understand delivery semantics and failure—not merely that you have used Kafka or Redis.

## Showcase topics
1. **Transactional outbox:** commit business state and an outgoing event in one database transaction; publish asynchronously.
2. **Idempotent consumers:** persist processed message identifiers or use a business idempotency key.
3. **Retry policy:** bounded retries with exponential backoff and jitter; route poison messages to a dead-letter queue.
4. **Ordering:** define the aggregate key and ordering requirement; avoid assuming global ordering.
5. **Caching:** define TTL, invalidation, stampede protection and stale-data behavior.
6. **Consistency:** state whether the workflow is strongly consistent or eventually consistent.

## Required evidence
Include sequence diagrams, failure scenarios, tests for duplicate delivery, and an explanation of what happens when the broker or database is unavailable.
