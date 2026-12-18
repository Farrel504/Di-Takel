# BRD | Dealer
Status DRAFT. BR-01,02; FR-02,03,04,09
## Owner
Andry Santoso. Auth F0, transaksi F1 setelah foundation gate.
## Business flow dan menu
Dashboard → Katalog Produk → Buat Pesanan → Pesanan Saya → Detail/Tracking. Hanya data DealerId dari API identity. Produk aktif, 1–20 item unik, qty 1–999, alamat seed, idempotency.
## API contract
Operation IDs: Dashboard, DealerCatalog, DealerCreateOrder, DealerOrders, DealerOrderDetail, DealerTracking. Gunakan `../docs/05-HTTP-CONTRACT.md` dan `../contracts/openapi.v1.json` untuk metode, path, parameter, tipe request/response dan status. Tidak rename sepihak. Frontend route/form sesuai HTTP contract Web; Web hanya typed client, server-side token dan explicit ViewModel. Backend controller/use case di module sesuai owner; tidak mengakses DB dari UI.
## SQL Server
catalog.Products, sales.Orders, sales.OrderItems, sales.OrderHistory, logistics.Shipments (read), auth.Dealers. Mapping dan constraints lihat `../docs/02-DATABASE.md`. DBA approve semua perubahan schema.
## Security dan acceptance
SEC-07..13,15,17,18,21,22. Dealer A tidak melihat order B; create SUBMITTED + item/history/audit atomik; resi hanya sesudah ship, no client ownership/state.
Test IDs: ST-13..20,24,25,28; UAT-02,03,08,09. Semua NOT RUN. Tulis test positif, negatif dan evidence aktual.
## Handoff
PR berisi route/DTO, halaman, policy, unit/integration tests, DB impact dan screenshot tersanitasi. Tidak menandai complete jika test belum berjalan. Review pemilik consumer/provider dan Agung untuk security-sensitive changes.

## Endpoint matrix per role
Base `/api/v1`. BFF header wajib; bearer wajib kecuali dua OTP endpoints.
| Method | Path | Parameter query/path | JSON body | Response sukses |
|---|---|---|---|---|
| GET | `/dashboard` | - | - | 200 Dashboard |
| GET | `/dealer/catalog` | q, page, pageSize | - | 200 ProductPage |
| POST | `/dealer/orders` | - | clientRequestId, items | 201 OrderCreated |
| GET | `/dealer/orders` | q, page, pageSize, status, from, to | - | 200 OrderPage |
| GET | `/dealer/orders/{id}` | id | - | 200 OrderDetail |
| GET | `/dealer/orders/{id}/tracking` | id | - | 200 Tracking |
