# BRD | Admin Penjualan
Status DRAFT. BR-03; FR-05,06,09
## Owner
Dicky Afriansyah. Auth F0, transaksi F1 setelah foundation gate.
## Business flow dan menu
Dashboard → Pesanan Masuk (SUBMITTED) → detail → process → handoff. Reject dari SUBMITTED/PROCESSING dengan alasan 5–300 karakter. No ship/deliver.
## API contract
Operation IDs: Dashboard, SalesInbox, SalesOrders, SalesOrderDetail, SalesProcess, SalesHandoff, SalesReject. Gunakan `../docs/05-HTTP-CONTRACT.md` dan `../contracts/openapi.v1.json` untuk metode, path, parameter, tipe request/response dan status. Tidak rename sepihak. Frontend route/form sesuai HTTP contract Web; Web hanya typed client, server-side token dan explicit ViewModel. Backend controller/use case di module sesuai owner; tidak mengakses DB dari UI.
## SQL Server
sales.Orders, sales.OrderItems, sales.OrderHistory, auth.Dealers, audit.Events. Mapping dan constraints lihat `../docs/02-DATABASE.md`. DBA approve semua perubahan schema.
## Security dan acceptance
SEC-07,09..13,15,17,18,21,22. Invalid transition/stale rowversion 409; wrong role 403; history/audit atomik; daftar masuk hanya SUBMITTED.
Test IDs: ST-13,14,17..21,25,28; UAT-04,05,10. Semua NOT RUN. Tulis test positif, negatif dan evidence aktual.
## Handoff
PR berisi route/DTO, halaman, policy, unit/integration tests, DB impact dan screenshot tersanitasi. Tidak menandai complete jika test belum berjalan. Review pemilik consumer/provider dan Agung untuk security-sensitive changes.

## Endpoint matrix per role
Base `/api/v1`. BFF header wajib; bearer wajib kecuali dua OTP endpoints.
| Method | Path | Parameter query/path | JSON body | Response sukses |
|---|---|---|---|---|
| GET | `/dashboard` | - | - | 200 Dashboard |
| GET | `/sales/inbox` | q, page, pageSize | - | 200 OrderPage |
| GET | `/sales/orders` | q, page, pageSize, status, from, to | - | 200 OrderPage |
| GET | `/sales/orders/{id}` | id | - | 200 OrderDetail |
| POST | `/sales/orders/{id}/process` | id | rowVersion | 200 OrderDetail |
| POST | `/sales/orders/{id}/handoff` | id | rowVersion | 200 OrderDetail |
| POST | `/sales/orders/{id}/reject` | id | rowVersion, reason | 200 OrderDetail |
