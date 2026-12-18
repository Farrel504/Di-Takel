# DFD & Threat Modeling | STRIDE
Design baseline, residual scores estimates, not verified. Only synthetic training. Threat actors: unauthorized local user, authenticated role misuse, malicious input, misconfiguration, repo secret leak.

## Context and Level 1 DFD
```mermaid
flowchart LR
 subgraph TB1[TB1 Browser]
 D[Dealer]
 S[Sales Admin]
 G[Warehouse]
 end
 subgraph TB2[TB2 Web HTTPS loopback]
 W[1 MVC Razor BFF]
 V[(Server-side session vault)]
 W <-->|ticket and binding| V
 end
 subgraph TB3[TB3 API and SQL boundary]
 A[2 Auth and RBAC]
 O[3 Catalog Order Sales Fulfillment Tracking]
 L[4 Audit]
 DB[(SQL Server training)]
 A <--> DB
 O <--> DB
 O --> L
 A --> L
 L --> DB
 end
 D <-->|forms and own tracking| W
 S <-->|forms and sales queue| W
 G <-->|forms and warehouse queue| W
 W <-->|TLS BFF key and token; OTP only once| A
 W <-->|TLS BFF key and user bearer| O
 subgraph TB4[TB4 Secrets and logs]
 K[External secrets and sanitized logs]
 end
 K --> W
 K --> A
 subgraph TB5[TB5 Repository and evidence]
 R[GitHub CI and restricted evidence]
 end
 R -.->|reviewed deployment| W
 R -.->|reviewed deployment| A
```
TB1→TB2 cookie/antiforgery and encoded UI; TB2→TB3 service key + user bearer, separate process, fixed client TLS; within TB3 API→SQL separate DB identity/least privilege; TB4 secrets outside repo and sanitized logs; TB5 reviewed Git/CI, no secrets/evidence leak. Browser never calls API directly. OTP simulation same requesting browser only, no SMS.

## Risk method
Likelihood L and Impact I: 1 low, 2 medium, 3 high; score L*I, 1-2 low, 3-4 medium, 6-9 high. Initial risk assumes controls absent; residual target is estimate, not tested. Actual risk after verification must be assessed in release gate.

| Threat | STRIDE | Boundary / scenario | Initial LxI | Controls / requirements | Test | Target residual |
|---|---|---|---|---|---|---|
| TH-01 | S/I | TB1/2 OTP replay, brute force, panel exposed | 3x3=9 | SEC-01..05 | ST-01..10 | 1x3=3 |
| TH-02 | S/E | TB1/2 session fixation, stolen cookie, disabled user | 2x3=6 | SEC-06,15 | ST-11,12,26 | 1x3=3 |
| TH-03 | I/E | TB1/2 dealer A accesses B order by ID or tampered filters | 3x3=9 | SEC-07,08,12 | ST-13..16 | 1x3=3 |
| TH-04 | T/E | TB1/2 user skips business stage or mass assigns role/status | 3x3=9 | SEC-07,12,13 | ST-14,20,21 | 1x3=3 |
| TH-05 | T | TB1/2 forged command via CSRF | 2x3=6 | SEC-09,06 | ST-17 | 1x3=3 |
| TH-06 | T/I/E | TB3 injection through search/route/input | 2x3=6 | SEC-10,16 | ST-18,27 | 1x3=3 |
| TH-07 | I/T | TB1/2 reflected/stored XSS steals session or changes UI | 2x3=6 | SEC-11,14 | ST-19,22 | 1x3=3 |
| TH-08 | R/T | TB2/3 status dispute, audit tampering, concurrent update | 2x3=6 | SEC-13,16,17 | ST-21,25,27,28 | 1x2=2 |
| TH-09 | D | TB1/2/3 flood OTP or query resources | 3x2=6 | SEC-04,18 | ST-08,09,29 | 2x2=4 |
| TH-10 | I | TB4/5 secrets in logs, repository or evidence | 2x3=6 | SEC-02,15,19,20 | ST-23,26,30,31 | 1x3=3 |
| TH-11 | T | TB2/3 duplicate order/resi or partial shipment writes | 2x3=6 | SEC-13,17 | ST-24,25 | 1x2=2 |
| TH-12 | D/I | TB3/5 loss of training DB or leaked backup | 2x2=4 | SEC-16,20 | ST-27,31 | 1x2=2 |
| TH-13 | S/E | TB2/3 direct API or spoofed service identity | 3x3=9 | SEC-21 | ST-32 | 1x3=3 |
| TH-14 | I/S | TB2/3 bearer exposed in frontend/browser/log or session not revoked | 3x3=9 | SEC-22 | ST-33,34 | 1x3=3 |
| TH-15 | T/I | TB2/3 misdirected client, insecure TLS, duplicate command retry | 2x3=6 | SEC-23 | ST-34 | 1x3=3 |
| TH-16 | E/T | TB2/3 contract drift or unsafe mock authentication | 2x3=6 | SEC-24 | ST-35 | 1x3=3 |

## Priority presentation case
TH-03 Broken Access Control / IDOR. Dealer A must not see Dealer B detail even if ID is known; compare authorized own order and foreign order with separate sessions, confirm list/dashboard/history scope and unchanged DB. Show sanitized evidence and test ID, not sensitive request data. Alternative priority TH-01 OTP exposure/replay. Residual simulation risk remains: a person controlling the local browser can see its OTP by design; this is not a real proof of phone possession. Local-only restriction cannot protect against a malicious machine administrator. Production requires real trusted OTP channel and a new threat review.
