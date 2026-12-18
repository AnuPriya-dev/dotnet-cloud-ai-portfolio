# 08 — Reliability and Observability

## Three pillars
- **Logs:** structured events with trace/correlation IDs; redact sensitive values.
- **Metrics:** request rate, error rate, latency percentiles, saturation and queue depth.
- **Traces:** follow a request across API, database, broker and downstream services.

## Operational readiness
- Define service-level indicators (SLIs) and service-level objectives (SLOs).
- Create actionable alerts tied to user impact.
- Separate liveness from readiness.
- Document dashboards, runbooks, escalation and incident review.
- Test graceful shutdown, dependency outage and recovery.

Avoid claiming an availability percentage unless supported by measured data and a defined measurement window.
