# 07 — DevOps and Platform Engineering

## Pipeline stages
1. Restore and build
2. Formatting and static checks
3. Unit and integration tests
4. Dependency and security scanning
5. Container build and artifact publication
6. Deployment to a controlled environment
7. Smoke tests and health verification
8. Progressive rollout and rollback

## Infrastructure as Code
Use Terraform modules with explicit inputs, pinned provider versions, remote state, state locking and environment separation. Never commit state files or credentials.

## Release safety
Document deployment strategy, database migration compatibility, feature flags, rollback triggers and ownership.
