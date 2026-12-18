# Rollback policy

Tidak ada rollback destruktif otomatis untuk baseline F0. Jika skrip gagal sebelum `SchemaVersions` tercatat, hentikan dan minta DBA meninjau transaksi/objek; jangan drop objek secara otomatis. Setelah versi diterapkan, koreksi hanya melalui skrip versi baru yang direview. Pemulihan darurat menggunakan backup/restore terisolasi yang disetujui DBA, bukan `DROP`, seed ulang, atau rollback script terhadap database pengguna.
