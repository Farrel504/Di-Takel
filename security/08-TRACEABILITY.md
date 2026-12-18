# Requirement Traceability Matrix (RTM)
Map requirement -> risk -> test -> implementation task. All implementation/test evidence pending. Update with actual file paths/commit/test results.

| Requirement | Threat | Test cases | Task | Evidence |
|---|---|---|---|---|
| SEC-01 | TH-01 | ST-01,02 | T02 | PENDING |
| SEC-02 | TH-01,10 | ST-03,04,05,23 | T03 | PENDING |
| SEC-03 | TH-01 | ST-04,06,07 | T03 | PENDING |
| SEC-04 | TH-01,09 | ST-08,09 | T03 | PENDING |
| SEC-05 | TH-01,10 | ST-10,23 | T03 | PENDING |
| SEC-06 | TH-02,05 | ST-11,12 | T03 | PENDING |
| SEC-07 | TH-03,04 | ST-13,14 | T04 | PENDING |
| SEC-08 | TH-03 | ST-14,15,16 | T04,T06,T08,T09 | PENDING |
| SEC-09 | TH-05 | ST-17 | T02,T03 | PENDING |
| SEC-10 | TH-06 | ST-18 | T01,T05..T09 | PENDING |
| SEC-11 | TH-07 | ST-19,22 | T02,T05 | PENDING |
| SEC-12 | TH-03,04 | ST-16,20 | T04,T06..T08 | PENDING |
| SEC-13 | TH-04,08,11 | ST-21,24,25 | T01,T06..T08 | PENDING |
| SEC-14 | TH-07 | ST-22 | T02 | PENDING |
| SEC-15 | TH-02,10 | ST-23,26 | T02,T03 | PENDING |
| SEC-16 | TH-06,08,12 | ST-27 | T01,T12 | PENDING |
| SEC-17 | TH-08,11 | ST-23,25,28 | T09 | PENDING |
| SEC-18 | TH-09 | ST-09,29 | T02,T05 | PENDING |
| SEC-19 | TH-10 | ST-30 | T11 | PENDING |
| SEC-20 | TH-10,12 | ST-31 | T12,T13 | PENDING |

| Business requirement | UAT | Security linkage |
|---|---|---|
| FR-01 | UAT-01 | SEC-01..07,09,15 |
| FR-02 | UAT-02,09 | SEC-07,08,10,11,18 |
| FR-03 | UAT-02,03 | SEC-08,09,12,13,17 |
| FR-04 | UAT-03,08 | SEC-07,08,11,14 |
| FR-05 | UAT-04 | SEC-07,10,18 |
| FR-06 | UAT-04,05,10 | SEC-07,09,12,13,17 |
| FR-07 | UAT-06 | SEC-07,08,12,13 |
| FR-08 | UAT-06,07,10 | SEC-07,09,12,13,17 |
| FR-09 | UAT-01,03,09 | SEC-07,08,18 |
| FR-10 | UAT-04..08 | SEC-13,15,16,17 |
| FR-11 | UAT-01 + ST-01,02 | SEC-01..05 |

## Split-host RTM extension
| Requirement | Threat | Tests | Task | Evidence |
|---|---|---|---|---|
| SEC-21 | TH-13 | ST-32 | T02,T04 | PENDING |
| SEC-22 | TH-14 | ST-33,34 | T03 | PENDING |
| SEC-23 | TH-15 | ST-34 | T02 | PENDING |
| SEC-24 | TH-16 | ST-35 | T00,T04,T05a | PENDING |
