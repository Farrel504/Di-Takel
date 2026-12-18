# Security Test Plan & Evidence Register
All cases NOT RUN until execution. Test only authorized local training instance and disposable SQL test DB. Use two browser profiles and seed users, test clock for TTL, parallel test clients for races. Do not save raw OTP/session/auth headers or secrets. Record test ID, commit, timestamp UTC, tool, expected, actual, status, evidence link. Unit tests cannot replace SQL integration/concurrency tests.

| ID | Scenario / steps | Expected result | Status |
|---|---|---|---|
| ST-01 | Start non-Development with simulation enabled, then disabled; try login/panel | Enabled fails startup; disabled no simulated login or panel | NOT RUN |
| ST-02 | Dev flag off; wrong Host/non-loopback through test host; normal HTTPS localhost | Nonlocal/disabled denied, only allowed local config works, no actual SMS | NOT RUN |
| ST-03 | Request OTP for seed; inspect challenge shape, response headers and DB columns | 6 digits, 120s expiry, keyed MAC only, no-store | NOT RUN |
| ST-04 | Verify correct OTP before expiry; then replay and use expired challenge in isolated tests | First success only; replay/expired fail, no new session | NOT RUN |
| ST-05 | Request in browser A; browser B attempts same challenge; refresh/panel route probe | No raw OTP retrieval endpoint or cross-browser visibility; B denied | NOT RUN |
| ST-06 | Two simultaneous verify calls on one challenge in SQL integration test | Exactly one consume and session; other denied | NOT RUN |
| ST-07 | Resend after cooldown; verify old and new challenge; disable user before verify | Old revoked; new works once if active; inactive denied | NOT RUN |
| ST-08 | Test resend cooldown, phone/IP/global request counts and verify limits with test clock | Thresholds from SEC-04 enforced, 429 + Retry-After where rate-limited; challenge attempt max 5 | NOT RUN |
| ST-09 | Parallel calls over rate threshold, switch browser, simulate DB rate store failure | Atomic limits hold, not reset by new browser/resend; fail closed | NOT RUN |
| ST-10 | Unknown and known phone request/incorrect verify with clean counters | Generic same shape/status, unknown never signs in; no raw phone in logs | NOT RUN |
| ST-11 | Inspect cookie flags; compare pre/post-login identifiers; logout then reuse old cookie | Secure HttpOnly SameSite, new session, revoked old session denied | NOT RUN |
| ST-12 | Advance test clock 30m idle/8h absolute; disable user/change role | Expired/disabled/revoked identity denied or role refreshed before authorization | NOT RUN |
| ST-13 | Anonymous open protected route; each role open other role page | 401/redirect for anonymous; 403 wrong role; no protected content | NOT RUN |
| ST-14 | Direct POST to foreign role command with valid own antiforgery | 403, no order/history change | NOT RUN |
| ST-15 | Dealer A read own order then request B detail ID, list, history, dashboard | Own 200; foreign 404; only own rows/aggregates; no leakage | NOT RUN |
| ST-16 | Warehouse access SUBMITTED; Dealer tampers DealerId/actor/state in create | 404 out of warehouse scope; no foreign owner/state assignment | NOT RUN |
| ST-17 | Remove/alter antiforgery on each Web mutation incl OTP/logout; attempt GET mutation | 400 invalid token or denied route; no side effect | NOT RUN |
| ST-18 | Submit quotes/special characters to search; inspect generated query safely | Parameterized query, input literal/validation; no SQL error or unrelated rows | NOT RUN |
| ST-19 | Use inert HTML-like marker in permitted text and search; inspect DOM | Encoded as text, no script execution or unsafe DOM injection | NOT RUN |
| ST-20 | Qty zero, negative, >999, duplicate products, inactive product, >20 lines; bad tracking/reason; overpost status | Reject invalid, no unauthorized field update or partial record | NOT RUN |
| ST-21 | Try skip state, repeat terminal transition, stale rowversion and simultaneous admin update | 409 invalid/conflict; one valid transition only | NOT RUN |
| ST-22 | Inspect CSP, nosniff, referrer, frame protection, HTTPS, cache headers | Headers match SEC-11/14; protected/OTP no-store, no third-party request | NOT RUN |
| ST-23 | Inspect logs/audit/DB/response URL after valid and invalid flows; no raw secret capture | No OTP, token, raw phone or secret; sanitized security events | NOT RUN |
| ST-24 | Repeat same submit ID/same payload then different payload; duplicate tracking across orders | One order for identical retry; 409 mismatch/duplicate tracking | NOT RUN |
| ST-25 | Inject controlled DB failure in history/audit/shipment insert on test DB | Full rollback; no inconsistent status, items or shipment | NOT RUN |
| ST-26 | Trigger handled error and external return URL | Generic error correlation; safe local redirect only, no stack/SQL | NOT RUN |
| ST-27 | Verify runtime SQL permissions on test DB and negative DDL/history update/delete | Runtime cannot DDL or alter audit/history; app required queries still work | NOT RUN |
| ST-28 | Create order and advance statuses; attempt denied operation | UTC actor/event correlation; immutable history; denial event logged safely | NOT RUN |
| ST-29 | Excessive page size/body/date/filters; rate event cleanup | Limits enforced, no unbounded query; cleanup removes expired records only | NOT RUN |
| ST-30 | Execute SAST baseline, triage, fix, rescan and separate SCA/secret scan | Actual reports with all findings triaged, release blocker rules satisfied | NOT RUN |
| ST-31 | Review backup/restore test, repo and ZIP for secrets/data, teardown | No secrets/real data, isolated recoverable DB, simulation disabled after demo | NOT RUN |

## Evidence template (append actual rows)
| Test ID | Commit / environment / UTC | Command or steps | Expected | Actual | Status PASS/FAIL/BLOCKED | Evidence path | Reviewer |
|---|---|---|---|---|---|---|---|
| - | - | - | - | - | NOT RUN | - | - |

Severity: Critical/High release blocker; Medium/Low require documented treatment and approval. Retest failures after fix, keep initial evidence. Automated tests should name IDs (e.g. ST15_DealerCannotReadForeignOrder) and use WebApplicationFactory + real SQL test DB for integration when authorized. Use fake clock only for time-sensitive deterministic tests, and add manual HTTPS/cookie checks. Evidence requirements in evidence/README.md.

## Split-host security cases
| ID | Scenario | Expected | Status |
|---|---|---|---|
| ST-32 | API direct calls without BFF key, without bearer, invalid bearer, wrong role, spoofed actor headers; both hosts invalid Host/nonlocal | 401/403/404 as appropriate; no data/state leakage, actor derived only from live session | NOT RUN |
| ST-33 | Inspect Web browser storage, cookies, HTML and network; verify server-side token, revoke, API session expiry, vault restart | No API bearer/key/SQL credentials in browser; stale/expired sessions denied; logout clears vault/cookie; API revocation confirmed or failure explicitly logged | NOT RUN |
| ST-34 | API TLS certificate mismatch, timeout, redirect, DB unavailable, API revoke failure | fail closed, no credential forwarding, no auto mutation retry, safe 503, logout local state cleared without falsely claiming revoke | NOT RUN |
| ST-35 | Contract fixture/schema validation, dependency graph, unimplemented planned route, direct role and ownership tests | spec alignment, Web no EF/SQL, no fake success/auth, unimplemented routes 404 or authorized 501 | NOT RUN |
