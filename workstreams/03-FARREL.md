# Workstream | Farrel Adyatma Alimin
Usulan pembagian berdasarkan brief hlm 4, bukan assignment final.
Branch: `feature/warehouse-fulfillment-tracking`. Tasks: T08,T09 warehouse,T10.
## Read before work
AGENTS.md, PROGRESS.md, TASKS.md, brd/04-WAREHOUSE.md. API/SQL contract baseline harus approved.
## Ownership
Api/Modules/Fulfillment,Tracking; Application/Modules/Fulfillment,Tracking; Web/Areas/Warehouse; Contracts/V1/Warehouse. Path source mengikuti prefix `src/DiTakel.` pada architecture; shared files perlu review.
Pack/ship/deliver + dealer tracking API projection (ownership filter); Andry consumes projection. SQL logistics.Shipments dan shared transition review. Jalankan concurrency test dan full-flow integration bersama tim.
## Step by step
1. Sync develop dan checkout branch sesuai docs/08, setelah F0 diterima untuk fitur. Periksa task dan contract operation IDs.
2. Buat perubahan kecil di scope. Dev: implement API/use case + test, typed frontend client + Razor ViewModel/view + test; gunakan fixtures isolated bila provider belum siap. Support: review artifact/execute authorized test dan catat evidence.
3. Jalankan build/test relevan, negative tests, review security dan SQL impact. Jangan eksekusi DDL user, push atau merge tanpa izin.
4. Update PROGRESS, evidence, PR dengan FR/SEC/test IDs. Independent review, consumer/provider/DBA approval untuk shared changes.
## Definition of done
Scope approved, contract compliance, actual test results (or BLOCKED), no secret/data leak, PR review. Foundation tasks stop di F0 gate; fitur stop di module integration checkpoint.
