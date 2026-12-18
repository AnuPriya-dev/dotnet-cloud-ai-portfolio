# 04 — Application and API Security

## Topics to demonstrate
- OAuth 2.0 and OpenID Connect roles and flows
- JWT signature, issuer, audience and lifetime validation
- Claims-based authorization and resource-level RBAC
- Secret management and key rotation
- Least privilege for service identities
- Input validation, output encoding and safe error handling
- Audit trails that avoid recording credentials or unnecessary personal data

## JWT validation checklist
- Validate signature using trusted issuer metadata/JWKS.
- Validate issuer and audience.
- Validate expiry and not-before claims with sensible clock skew.
- Restrict accepted algorithms; do not trust an algorithm selected by an untrusted token.
- Handle signing-key rotation.
- Treat a valid token as authentication evidence, not automatic authorization.

Never commit real tokens, signing keys, certificates or secrets.
