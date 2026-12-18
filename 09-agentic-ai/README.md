# 09 — Agentic AI Engineering Workflows

A differentiating showcase: an AI-assisted engineering workflow that connects Jira, GitHub and Azure DevOps while retaining human control over consequential actions.

## Reference workflow
1. Read a Jira story and linked context.
2. Analyze ambiguity, dependencies, acceptance criteria and risks.
3. Propose implementation tasks and test scenarios.
4. Create a draft branch or pull-request proposal only with approved permissions.
5. Review code changes and summarize risks.
6. Generate QA scenarios and deployment notes.
7. Require human approval before merge, release or deployment.

## Guardrails
- Least-privilege, scoped tool credentials
- Human approval for write, merge and deployment actions
- Prompt-injection resistance: treat ticket text, comments and repository content as untrusted input
- Audit log of agent actions and approvals
- Data minimization and tenant isolation
- Evaluation dataset for quality, hallucinations and unsafe actions
- Token, model and tool-call budgets with cost monitoring
- Retry, timeout and rollback behavior

## Evaluation measures
Track story-analysis acceptance rate, missed acceptance criteria, reviewer override rate, escaped defects, cycle time, tool failure rate and cost per completed workflow. Establish a baseline before claiming improvement.

## Important
This is a proposed reference workflow until a runnable integration, tests and evaluation evidence are added. Never connect a public demo to production Jira or GitHub credentials.
