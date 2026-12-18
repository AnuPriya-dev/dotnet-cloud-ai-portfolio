# 05 — Data Engineering and Performance

## SQL performance case study template
For each optimization, capture:
- Business query and workload shape (synthetic data)
- Baseline execution plan and elapsed time
- Row counts, selectivity and existing indexes
- Change made and why
- Post-change execution plan and measured result
- Write overhead, storage cost and regression risk

## Topics
- Index design: key order, included columns, selectivity and write amplification
- Query shape: sargability, parameterization, pagination and avoiding N+1 queries
- EF Core: projection, tracking behavior, compiled queries where justified
- Dapper: explicit SQL and mapping trade-offs
- Transactions, isolation levels, locking and deadlocks
- Data lifecycle, archival and retention

Do not publish invented performance numbers. Reproduce results and include environment details.
