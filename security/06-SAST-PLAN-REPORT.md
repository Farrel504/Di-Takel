# SAST Plan, Triage & Remediation Report
Current status: **dedicated SAST NOT RUN / BLOCKED**. F0 source now exists, but `semgrep`, `codeql`, and `gitleaks` are unavailable locally; no reviewed local C# ruleset was supplied. Do not infer zero findings from the build. A zero-finding report requires actual scanner output and scope review.

## Initial foundation evidence (2026-12-18)

| Check | Command / tool | Result | Scope / limitation |
|---|---|---|---|
| .NET recommended analyzers | `dotnet build src/DiTakel.sln --configuration Release --no-restore` | Exit 0; 0 warnings, 0 errors at final run | Compilation plus SDK analyzers; **not a dedicated SAST scan**. |
| NuGet SCA | `dotnet list src/DiTakel.sln package --vulnerable --include-transitive` | Exit 0; no vulnerable package reported by current NuGet advisory source | Dependency scan only; not code/secret scanning. |
| Dedicated SAST | Semgrep / CodeQL | NOT RUN — tools/rules not available | Findings/count: UNKNOWN. No scanner downloads or external uploads performed. |
| Secret scan | Gitleaks | NOT RUN — tool unavailable | Findings/count: UNKNOWN. |
| Baseline commit | Git metadata | Not available | Workspace root is not a Git repository; no commit SHA. |
| SQL execution | `sqlcmd` | NOT RUN | Tool exists, but no designated disposable database/DBA approval; scripts remain unexecuted. |

These rows are factual foundation build/SCA evidence and do not satisfy SEC-19. Triage/rescan remains pending; do not report SAST as passed.

## Tool plan
Primary SAST: Semgrep CLI with C# security rules, pinned tool/rule versions; .NET compiler analyzers with security rules enabled (including CA3000-series as applicable). Optional CodeQL only when available/licensed and approved. SCA (`dotnet list package --vulnerable --include-transitive`) and secret scanning (e.g. Gitleaks) complement but do not replace SAST. Agent verifies installed CLI/version and command syntax; no upload/source sharing to external service without approval. Prefer reviewed local rules and offline scan; install/download only with permission and record rule provenance. Do not assume default compiler analyzers cover all security rules.

## Execution sequence
1. Build MVP and record baseline commit, SDK, tool/rule version/hash, scope src (production source), optional separate tests scan, and exclusions (bin/obj/generated). Verify coverage for C# and Razor; manual review if rules do not parse Razor. Freeze baseline.
2. Run initial SAST; archive sanitized raw output, exit code and summary. Example commands below are intended for tools when installed; check help for exact version. A command failure is BLOCKED, not zero findings.
3. Triage all findings: valid, false positive with evidence, duplicate linked to canonical ID, or accepted open risk (reviewer). Assign owner/severity/SEC/ST IDs. Fix root cause, not symptom or scanner suppression; document code changes and regression tests.
4. Rescan with same rule set/scope and record new commit. Compare stable fingerprints/rule/location and explain differences. Confirm fixes by tests; triage newly detected findings too. Record unresolved risk and reviewer decision. Additional scan with changed rules is supplementary, not direct comparison.

```powershell
# Illustrative commands; use local approved rules and installed tools.
semgrep --version
semgrep scan --config ./security/rules/csharp-security.yml --metrics=off --json --output evidence/sast-initial.json src
# After remediation, same rules and scope:
semgrep scan --config ./security/rules/csharp-security.yml --metrics=off --json --output evidence/sast-rescan.json src
dotnet build -p:RunAnalyzers=true
dotnet list package --vulnerable --include-transitive
```
Rule path is intentionally a placeholder: agent must obtain/review compatible rules before executing; it is not supplied in starter kit. Preserve outputs locally and sanitize before submission. Do not pass secret flags or values in logs.

## Scan metadata
| Field | Initial | Rescan |
|---|---|---|
| Commit SHA | PENDING | PENDING |
| UTC timestamp | PENDING | PENDING |
| Tool/version/rules hash | PENDING | PENDING |
| Scope/exclusion | PENDING | PENDING |
| Command/exit code | NOT RUN | NOT RUN |
| Raw report sanitized path | - | - |
| Critical/High/Medium/Low counts | UNKNOWN | UNKNOWN |
| SCA / secret scan evidence | NOT RUN | NOT RUN |

## Finding and remediation register
| Finding ID / rule | File:line / commit | Severity | Issue / root cause | Impact | Triage / owner | Mitigation / code diff | Verification ST / evidence | Rescan disposition | Residual risk / reviewer |
|---|---|---|---|---|---|---|---|---|---|
| - | - | UNKNOWN | No scan executed | - | PENDING | - | NOT RUN | NOT RUN | PENDING |

Release rule: all findings triaged; no open Critical/High, no unresolved P0, no unverified fixes. False positive requires technical justification and reviewer. Accepted Medium/Low risk requires impact, mitigation, owner, deadline/review date and approver. Do not hide open finding counts. SAST does not prove absence of IDOR or logic flaws; use integration/security tests as well.

## V2 split-host addendum
Review both Web and API, server-side token vault, BFF key and SQL API identity; SEC-21..24/ST-32..35 required. F0 gate is not MVP release. All outcomes remain NOT RUN/HOLD until actual evidence and approval.
