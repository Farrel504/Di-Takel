# Workstream | Dicky Afriansyah
Usulan pembagian berdasarkan brief hlm 4, bukan assignment final.
Branch: `foundation/core lalu feature/sales-order-processing`. Tasks: T00–T04 (usulan lead foundation), T07,T09 sales.
## Read before work
AGENTS.md, PROGRESS.md, TASKS.md, brd/01-AUTH.md dan brd/03-SALES.md. API/SQL contract baseline harus approved.
## Ownership
Api/Modules/Identity,Sales; Application/Modules/Identity,Sales; Web/Areas/Sales; Web/Security; Contracts/V1/Auth,Sales. Path source mengikuti prefix `src/DiTakel.` pada architecture; shared files perlu review.
Foundation auth, BFF, shared DI/contract; setelah F0 sales inbox/process/handoff/reject. DBA approve SQL, Agung review OTP, peers review contract.
## Step by step
1. Sync develop dan checkout branch sesuai docs/08, setelah F0 diterima untuk fitur. Periksa task dan contract operation IDs.
2. Buat perubahan kecil di scope. Dev: implement API/use case + test, typed frontend client + Razor ViewModel/view + test; gunakan fixtures isolated bila provider belum siap. Support: review artifact/execute authorized test dan catat evidence.
3. Jalankan build/test relevan, negative tests, review security dan SQL impact. Jangan eksekusi DDL user, push atau merge tanpa izin.
4. Update PROGRESS, evidence, PR dengan FR/SEC/test IDs. Independent review, consumer/provider/DBA approval untuk shared changes.
## Definition of done
Scope approved, contract compliance, actual test results (or BLOCKED), no secret/data leak, PR review. Foundation tasks stop di F0 gate; fitur stop di module integration checkpoint.
