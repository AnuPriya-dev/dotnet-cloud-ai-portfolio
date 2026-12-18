# API tests

Add automated tests for the API and each meaningful use case.

Recommended coverage:
- Successful behavior
- Invalid input and validation failures
- Unauthorized and forbidden access
- Dependency timeout and unavailable dependency
- Duplicate request / idempotency behavior
- Contract compatibility

Suggested stack: xUnit, Microsoft.AspNetCore.Mvc.Testing, and test containers where integration dependencies are required.
