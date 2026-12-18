# Foundation Gate F0 (stop point)
Goal: 3 developers can start concurrently with stable API, SQL and UI skeleton. Not business MVP.

| Gate | Acceptance | Evidence |
|---|---|---|
| F0-01 | BRD/PRD, OpenAPI and SQL design reviewed; shared names fixed | signoff, commit |
| F0-02 | Web/API run independently, build all projects, correct dependency graph | build logs, solution tree |
| F0-03 | SQL scripts complete, DBA review and isolated training DB verification | script version + sanitized result |
| F0-04 | OTP auth working for 6 synthetic accounts via Web+API, replay/TTL/rate/role negative tests, token never exposed to browser | ST-01..14,17,23,32..35 (ST-14 memakai protected policy test fixture jika business command belum diimplementasikan; ulangi pada F1) |
| F0-05 | Layout shell per role, safe navigation, login/logout, typed clients, no business implementation, placeholders labeled belum tersedia | screenshot without OTP, UI test |
| F0-06 | API contract test fixtures and schema validation; planned business operations either unregistered (404) or explicit 501 after auth; no fake 2xx on real runtime | tests + endpoint inventory |
| F0-07 | CI builds/tests, scan baseline on existing foundation source, branch process reviewed | actual check links/scan findings |

F0 remains HOLD until approved by team. Missing SQL/SDK/security tests = BLOCKED. Do not treat mock contract responses as production API, do not seed fixed OTP or fake logged-in role. UI design/test fixture data kept outside production path. Business MVP gates remain separate. Feature branches only after F0 baseline approved; develop integration then F1. Test plan includes future tests marked NOT RUN. Initial scan foundation now, full MVP rescan later; no fabricated results.
