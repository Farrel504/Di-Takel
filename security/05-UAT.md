# User Acceptance Test (UAT)
All scenarios NOT RUN. Use seed accounts and local HTTPS. Tester and business reviewer must fill actual result, date, evidence and sign-off.

| ID | Actor | Steps | Expected | Status |
|---|---|---|---|---|
| UAT-01 | All six accounts | Login with dynamic OTP and logout individually | Role-specific menu; session revoked | NOT RUN |
| UAT-02 | Dealer A | Search catalog, choose two active products, qty, review and submit | Unique SUBMITTED order, correct total/items/address | NOT RUN |
| UAT-03 | Dealer B | Create own order, view list/detail and dashboard | Own order visible, A's order absent | NOT RUN |
| UAT-04 | Sales A | Open Pesanan Masuk, review A, start processing | PROCESSING, history updated | NOT RUN |
| UAT-05 | Sales B | Handoff A; reject another test order with reason | READY for A, REJECTED for test order; history | NOT RUN |
| UAT-06 | Warehouse A | Find A in fulfillment, pack then ship with SIM-DEMO001 | PACKING then SHIPPED, tracking saved | NOT RUN |
| UAT-07 | Warehouse B | Open shipment and mark delivered | DELIVERED, delivery timestamp/history | NOT RUN |
| UAT-08 | Dealer A | Refresh Pesanan Saya and open tracking | Timeline complete and correct tracking, no edit button | NOT RUN |
| UAT-09 | All roles | Filter, pagination, empty state, mobile 360px and desktop | Menus and pages readable, correct scope and feedback | NOT RUN |
| UAT-10 | Sales/Gudang | Two sessions update same order, refresh after conflict | One success, second clear conflict; no duplicate event | NOT RUN |

| Test ID | Actual result | Evidence | Tester / date | Reviewer / decision |
|---|---|---|---|---|
| - | NOT RUN | - | - | - |

Business sign-off: PENDING. UAT does not substitute for security testing.

## V2 split-host addendum
Review both Web and API, server-side token vault, BFF key and SQL API identity; SEC-21..24/ST-32..35 required. F0 gate is not MVP release. All outcomes remain NOT RUN/HOLD until actual evidence and approval.
