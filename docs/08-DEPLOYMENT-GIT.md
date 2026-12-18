# GitHub Monorepo, CI and Deployment
## Repository
Proposed private repository `DiTakel`, owner/org and usernames TBD by Surya. One repo for API, Web, contracts, SQL and docs. Invite only team, least privilege. Do not initialize separately per developer. No real data, dumps, secrets, .vs, bin/obj, user settings, certs or raw scan artifacts.

| Branch | Purpose | Owner / review |
|---|---|---|
| main | approved demo release only | Surya + reviewer |
| develop | integration baseline | Surya maintains; PR only |
| foundation/core | first shared solution, DB contracts and auth | Dicky proposed technical owner; Andry/Farrel review, Agung security, DBA SQL |
| feature/dealer-catalog-orders | dealer FE+BE | Andry |
| feature/sales-order-processing | sales FE+BE | Dicky |
| feature/warehouse-fulfillment-tracking | warehouse FE+BE; dealer tracking UI remains Andry | Farrel |
| docs/security-evidence | security docs/tests | Agung |
| docs/brd-uat | business docs, DFD, UAT | Nanang |
| chore/ci-deployment | pipeline/environment | Surya |
| fix/<issue-id>-<short-name> | scoped fixes from develop or release branch | assigned developer |
| release/v1.0.0-demo | optional stabilization from develop | Surya; merge approved changes back to develop |

Foundation PR -> develop first. After approved F0 create feature branches from same develop commit. Short-lived branches per feature allowed, avoid permanent branches per person. Each module independently uses contract fixtures; integration dependencies still need real order flow. Fetch/sync regularly, do not force push shared branches. For existing remote:
```powershell
git clone <REPO_URL>
cd DiTakel
git switch develop
git pull --ff-only origin develop
git switch -c feature/dealer-catalog-orders
# work and review diff
git add <reviewed-files>
git commit -m "feat(dealer): FR-03 create order"
git push -u origin feature/dealer-catalog-orders
```
Then open PR to develop. Owner initializes main/develop once, not each contributor. PR review 1 independent minimum; shared contract/DB/security additionally require appropriate owner and reviewer signoff. Squash merge, delete merged branch. No direct push to main/develop, no force push/deletion, dismiss stale approvals, require successful CI, resolve conversations. Configure rulesets/branch protection and CODEOWNERS where GitHub plan supports; if unavailable keep private and use maintainer-only merges + manual evidence; do not make repo public for feature availability. Official reference: https://docs.github.com/en/repositories/configuring-branches-and-merges-in-your-repository/managing-protected-branches/about-protected-branches .

## Shared-file rules
Program.cs/DI, contracts, solution, base layout, state machine, SQL shared tables, security middleware owned by foundation maintainer. Module contributors change via small separate PRs reviewed by impacted owners; no duplicate endpoints/DTOs. DBA controls numbered SQL script slots. `contracts/openapi.v1.json` and HTTP docs must change together; breaking changes require version/explicit consumer migration, not silent rename. PR includes FR/SEC IDs, test, DB impact, compatibility and evidence.

## CI required design (to implement F0)
GitHub Actions PR to develop/main and push protected branches: restore locked packages after initial lock creation, build Release, unit/contract tests, Web/API integration with isolated SQL Server test instance when configured, SAST (e.g. CodeQL C# if available or approved alternative), dependency and secret scans. Separate status jobs; test integration must not falsely pass if DB absent; release gate remains HOLD. Min permissions contents:read, pin external actions to reviewed commit SHA, no pull_request_target with untrusted code, no production secrets or self-hosted runner on untrusted PR. Do not use GitHub runner as public demo. Report scans sanitized; retain initial and rescan artifacts in approved restricted storage. Review tool licensing/availability with Surya.

## Local deployment
DBA executes reviewed SQL scripts, then configure user-secrets for API SQL, OTP/rate/BFF key and Web BFF key; trust local dev cert; run Api and Web separately. Sim default off; enable explicitly only on authorized local Dev machine. Verify non-dev fail-closed, no external bindings, no SMS. Use browser profiles for demo. No public deployment. Rollback via previous tagged app + DBA-approved compatible DB migration/backup restore to isolated training DB. No automatic destructive rollback. Final push and ZIP CyberAcademy by authorized team, not agent.
