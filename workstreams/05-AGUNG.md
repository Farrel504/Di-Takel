# Workstream | Agung Anugrah Pangestu, S.Kom
Usulan pembagian berdasarkan brief hlm 4, bukan assignment final.
Branch: `docs/security-evidence`. Tasks: T03/T04 review,T10,T11.
## Read before work
AGENTS.md, PROGRESS.md, TASKS.md, brd/01-AUTH.md, security/02-SECURITY-REQUIREMENTS.md. API/SQL contract baseline harus approved.
## Ownership
security/, evidence/, test cases under agreed tests folders. Path source mengikuti prefix `src/DiTakel.` pada architecture; shared files perlu review.
Review OTP, no plaintext/token log, access controls; run security tests/SAST triage, record actual evidence; jangan screenshot raw OTP. No approval sendiri untuk code changes.
## Step by step
1. Sync develop dan checkout branch sesuai docs/08, setelah F0 diterima untuk fitur. Periksa task dan contract operation IDs.
2. Buat perubahan kecil di scope. Dev: implement API/use case + test, typed frontend client + Razor ViewModel/view + test; gunakan fixtures isolated bila provider belum siap. Support: review artifact/execute authorized test dan catat evidence.
3. Jalankan build/test relevan, negative tests, review security dan SQL impact. Jangan eksekusi DDL user, push atau merge tanpa izin.
4. Update PROGRESS, evidence, PR dengan FR/SEC/test IDs. Independent review, consumer/provider/DBA approval untuk shared changes.
## Definition of done
Scope approved, contract compliance, actual test results (or BLOCKED), no secret/data leak, PR review. Foundation tasks stop di F0 gate; fitur stop di module integration checkpoint.
