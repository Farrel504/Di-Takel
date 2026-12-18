# Workstream | Andry Santoso
Usulan pembagian berdasarkan brief hlm 4, bukan assignment final.
Branch: `feature/dealer-catalog-orders`. Tasks: T05a (shared UI F0 dengan approval), T05,T06,T09 dealer.
## Read before work
AGENTS.md, PROGRESS.md, TASKS.md, brd/02-DEALER.md. API/SQL contract baseline harus approved.
## Ownership
Api/Modules/Catalog,Ordering; Application/Modules/Catalog,Ordering; Web/Areas/Dealer; Contracts/V1/Catalog,Orders. Path source mengikuti prefix `src/DiTakel.` pada architecture; shared files perlu review.
Catalog read, order create/list/detail, dealer tracking UI; SQL catalog.Products dan proposal sales shared. Farrel supplies tracking projection. Tidak mengubah state machine atau shared Orders DTO sendiri.
## Step by step
1. Sync develop dan checkout branch sesuai docs/08, setelah F0 diterima untuk fitur. Periksa task dan contract operation IDs.
2. Buat perubahan kecil di scope. Dev: implement API/use case + test, typed frontend client + Razor ViewModel/view + test; gunakan fixtures isolated bila provider belum siap. Support: review artifact/execute authorized test dan catat evidence.
3. Jalankan build/test relevan, negative tests, review security dan SQL impact. Jangan eksekusi DDL user, push atau merge tanpa izin.
4. Update PROGRESS, evidence, PR dengan FR/SEC/test IDs. Independent review, consumer/provider/DBA approval untuk shared changes.
## Definition of done
Scope approved, contract compliance, actual test results (or BLOCKED), no secret/data leak, PR review. Foundation tasks stop di F0 gate; fitur stop di module integration checkpoint.
