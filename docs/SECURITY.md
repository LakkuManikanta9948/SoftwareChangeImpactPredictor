# Security Baseline

- Never commit GitHub tokens, AI keys, passwords or connection strings.
- Store integration credentials encrypted at rest; protect encryption keys with a managed secret store.
- Request only repository permissions required for indexing and PR analysis.
- Verify GitHub webhook HMAC signatures before processing events.
- Derive tenant scope from authenticated organisation membership, not untrusted request parameters.
- Re-check tenant ownership inside background jobs.
- Redact credentials and source secrets from logs and reports.
- Do not send private source code to external AI unless the organisation explicitly enables that data flow.
- Apply request validation, rate limits, antiforgery protection and secure cookies.
- Keep repository workspaces isolated and delete them according to retention policy.
