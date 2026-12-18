# PROGRESS | DiTakel

## Status saat ini

Foundation F0 sudah dibuat pada workspace lokal; **gate tetap HOLD** untuk review bersama. Tidak ada fitur transaksi F1. Folder belum merupakan Git repository (`git status` menghasilkan fatal: not a git repository); belum ada branch/commit/push. Tidak ada SQL yang dieksekusi.

| Task | Status | Hasil / blocker |
|---|---|---|
| T00 | IMPLEMENTED | Solution .NET 10 dan monorepo `src/`, project backend/frontend terpisah, workflow CI build/test ber-pin SHA. GitHub repo/branch process belum dibuat oleh owner. |
| T01 | IMPLEMENTED / DBA REVIEW PENDING | Contracts DTO, entity/mapping EF Core, canonical state machine, SQL 001–005 dan rollback policy. DBA belum ditunjuk/review; skrip tidak dijalankan. |
| T02 | IMPLEMENTED | Loopback HTTPS/Host guard, BFF key, body/concurrency/OTP outer limits, CSP/headers, antiforgery global MVC, typed client fixed HTTPS. Local certificate trust belum diuji. |
| T03 | CODED / RUNTIME NOT VERIFIED | OTP HMAC/CSPRNG, browser binding, persistent serializable rate events, one-time consume, hashed bearer/session TTL, API role lookup, Web memory vault/logout. Perlu SQL Server, secrets lokal, dan security integration tests. |
| T04 | PARTIAL / TESTS BLOCKED | API fallback deny-by-default, role policies, `ICurrentActor` dealer scope primitive. Negative auth/ownership tests belum dapat dijalankan; business routes sengaja belum didaftarkan (404). |
| T05a | IMPLEMENTED | Login/logout dan role shell; menu bisnis berstatus “Belum tersedia”, tidak ada fake data. |
| T11 | BLOCKED / NOT RUN | Scanner khusus Semgrep/CodeQL dan secret scanner Gitleaks tidak tersedia; rules belum tersedia/ditinjau. .NET analyzer build dan SCA dicatat terpisah di `security/06-SAST-PLAN-REPORT.md`. |
| F0 Gate | HOLD | Persetujuan BRD/API/DB, DBA review/isolated DB, OTP/security tests, SAST triage, dan review manusia masih diperlukan. |

## Verifikasi aktual

| UTC | Command | Exit / hasil | Bukti dan batas |
|---|---|---|---|
| 2026-12-18 03:18 UTC | `dotnet build src/DiTakel.sln --configuration Release --no-restore` | 0; 0 warning, 0 error | Build solution lokal; SDK 10.0.101. |
| 2026-12-18 03:18 UTC | `dotnet test src/DiTakel.sln --configuration Release --no-build --no-restore` | 0; 15 passed, 0 failed, 0 skipped | Contract/OpenAPI fixtures, state-machine, dan EF model mapping; bukan integration/security tests SQL. |
| 2026-12-18 03:18 UTC | `dotnet restore src/DiTakel.sln --locked-mode` | 0 | Lock files berhasil digunakan. |
| 2026-12-18 03:18 UTC | `dotnet list src/DiTakel.sln package --vulnerable --include-transitive` | 0; tidak melaporkan vulnerable packages | SCA NuGet saja, bukan SAST/secret scan. |
| 2026-12-18 03:21 UTC | Static hash/DDL review SQL 001, 002, 003, 005 | 0; 4 SHA-256 script hashes cocok, tidak ada `DROP`/`TRUNCATE` | Pemeriksaan berkas saja; sintaks/constraint tetap menunggu DBA/SQL Server. |
| 2026-12-18 03:18 UTC | dedicated SAST/secret scan | NOT RUN | `semgrep`, `codeql`, `gitleaks` tidak tersedia di environment. Jangan tafsirkan sebagai zero findings. |
| 2026-12-18 03:18 UTC | SQL runtime verification / `sqlcmd` | NOT RUN | `sqlcmd` tersedia, tetapi tidak ada DB latihan/izin DBA; tidak ada koneksi atau eksekusi skrip. |

## Review dan keputusan yang masih diperlukan

- Business scope/UAT: Nanang; API/FE-BE contract: Andry, Dicky, Farrel; OTP/security: Agung; environment/Git/DB: Surya; SQL: DBA yang ditunjuk — seluruh approval masih mengikuti status PENDING pada BRD.
- Catat review/approval F0 oleh manusia di sini sebelum anggota mulai F1. Sesudah F0 diterima, Andry melanjutkan T05/T06/T09 dealer; Farrel T08/T09 warehouse; gunakan branch dari `develop` yang sudah disetujui.
- Baseline source belum mempunyai commit SHA karena repo Git belum disiapkan. Tidak ada bukti SAST, OTP SQL, certificate, atau authorization integration yang dibuat-buat.
