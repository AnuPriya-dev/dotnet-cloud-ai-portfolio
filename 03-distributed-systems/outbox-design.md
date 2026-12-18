# Transactional Outbox — Design Note

## Problem
A service updates its database and publishes an event. If the database commit succeeds but broker publication fails, downstream systems never learn about the change. If publication happens first and the database commit fails, consumers see an event for state that does not exist.

## Approach
Within one database transaction:
1. Apply the business state change.
2. Insert an outbox record containing event ID, aggregate ID, event type, payload and creation time.
3. Commit both changes atomically.

A background publisher reads pending records, publishes them, and marks them dispatched. Consumers remain idempotent because delivery can be repeated.

## Trade-offs
- The outbox avoids a distributed transaction between the database and broker.
- Delivery is typically at-least-once, not magically exactly-once end-to-end.
- Polling adds latency and database load; CDC can be considered at higher scale.
- Poison events need bounded retries, alerting and a recovery process.

## Failure cases to test
- Process crashes after database commit but before publish.
- Broker accepts event but publisher crashes before marking it dispatched.
- Consumer receives the same event more than once.
- Event schema changes while older messages remain queued.
