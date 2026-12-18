# Architecture Principles

1. **Business capability first:** boundaries follow cohesive business responsibilities.
2. **Contract before implementation:** APIs and events have explicit schemas and compatibility rules.
3. **Secure by default:** authenticate callers, authorize every operation, protect secrets and minimize data.
4. **Failure is expected:** timeouts, retries, idempotency and dead-letter handling are designed up front.
5. **Observable by design:** logs, metrics, traces and correlation identifiers cross service boundaries.
6. **Evolution over ceremony:** introduce a service, broker or abstraction only when its operational cost is justified.
7. **Data ownership is explicit:** each service owns its writes; cross-service reads use deliberate contracts or projections.
