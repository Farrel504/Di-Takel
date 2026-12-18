# BRD | Authentication / Semua role
Status DRAFT. BR-05; FR-01,11
## Owner
Dicky (foundation), Agung (security review). Auth F0, transaksi F1 setelah foundation gate.
## Business flow dan menu
Login nomor HP; request; panel OTP same-browser; verify; dashboard sesuai role; logout.
## API contract
Operation IDs: AuthRequest, AuthVerify, AuthMe, AuthLogout. Gunakan `../docs/05-HTTP-CONTRACT.md` dan `../contracts/openapi.v1.json` untuk metode, path, parameter, tipe request/response dan status. Tidak rename sepihak. Frontend route/form sesuai HTTP contract Web; Web hanya typed client, server-side token dan explicit ViewModel. Backend controller/use case di module sesuai owner; tidak mengakses DB dari UI.
## SQL Server
auth.Dealers, auth.Users, auth.OtpChallenges, auth.RateLimitEvents, auth.Sessions, audit.Events. Mapping dan constraints lihat `../docs/02-DATABASE.md`. DBA approve semua perubahan schema.
## Security dan acceptance
SEC-01..07,09,15,17,21..24. OTP TTL/one-time/throttle, invalid/unknown generic, no token in browser, six accounts, role denial, simulation fail closed.
Test IDs: ST-01..14,17,23,32..35; UAT-01. Semua NOT RUN. Tulis test positif, negatif dan evidence aktual.
## Handoff
PR berisi route/DTO, halaman, policy, unit/integration tests, DB impact dan screenshot tersanitasi. Tidak menandai complete jika test belum berjalan. Review pemilik consumer/provider dan Agung untuk security-sensitive changes.

## Endpoint matrix per role
Base `/api/v1`. BFF header wajib; bearer wajib kecuali dua OTP endpoints.
| Method | Path | Parameter query/path | JSON body | Response sukses |
|---|---|---|---|---|
| POST | `/auth/otp/request` | - | phone, bindingToken | 200 OtpResponse |
| POST | `/auth/otp/verify` | - | challengeId, code, bindingToken | 200 AuthSession |
| GET | `/auth/me` | - | - | 200 Actor |
| POST | `/auth/logout` | - | - | 204 no body |
