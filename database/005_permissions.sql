SET NOCOUNT ON;
SET XACT_ABORT ON;
IF DB_NAME() <> N'DiTakel_Training' THROW 51000, 'Wrong database. Select DiTakel_Training explicitly.', 1;
IF OBJECT_ID(N'dbo.SchemaVersions', N'U') IS NULL OR (SELECT COUNT(*) FROM dbo.SchemaVersions WHERE VersionNo IN (1,2,3)) <> 3 THROW 51002, 'Run schema and seed versions first.', 1;
DECLARE @Version int = 5;
DECLARE @ScriptHash binary(32) = 0x1b32f4f3650646027db8b0e539fc21178c8346bc02ce098d5ab3e75c9a995810;
IF EXISTS (SELECT 1 FROM dbo.SchemaVersions WHERE VersionNo = @Version)
BEGIN
    IF EXISTS (SELECT 1 FROM dbo.SchemaVersions WHERE VersionNo = @Version AND ScriptHash = @ScriptHash) RETURN;
    THROW 51001, 'Schema version 005 hash mismatch. DBA review required.', 1;
END;
IF DATABASE_PRINCIPAL_ID(N'ditakel_runtime') IS NULL THROW 51005, 'DBA must provision the dedicated ditakel_runtime user before grants.', 1;

BEGIN TRY
    BEGIN TRANSACTION;
    IF DATABASE_PRINCIPAL_ID(N'ditakel_runtime_role') IS NULL CREATE ROLE ditakel_runtime_role AUTHORIZATION dbo;
    ALTER ROLE ditakel_runtime_role ADD MEMBER ditakel_runtime;
    GRANT SELECT ON auth.Dealers TO ditakel_runtime_role;
    GRANT SELECT ON auth.Users TO ditakel_runtime_role;
    GRANT SELECT, INSERT ON auth.OtpChallenges TO ditakel_runtime_role;
    GRANT UPDATE (Attempts, ConsumedUtc, RevokedUtc) ON auth.OtpChallenges TO ditakel_runtime_role;
    GRANT SELECT, INSERT ON auth.RateLimitEvents TO ditakel_runtime_role;
    GRANT SELECT, INSERT ON auth.Sessions TO ditakel_runtime_role;
    GRANT UPDATE (LastSeenUtc, RevokedUtc) ON auth.Sessions TO ditakel_runtime_role;
    GRANT SELECT ON catalog.Products TO ditakel_runtime_role;
    GRANT SELECT, INSERT, UPDATE ON sales.Orders TO ditakel_runtime_role;
    GRANT SELECT, INSERT ON sales.OrderItems TO ditakel_runtime_role;
    GRANT SELECT, INSERT ON sales.OrderHistory TO ditakel_runtime_role;
    GRANT SELECT, INSERT ON logistics.Shipments TO ditakel_runtime_role;
    GRANT SELECT, INSERT ON audit.Events TO ditakel_runtime_role;
    INSERT dbo.SchemaVersions(VersionNo,ScriptHash) VALUES(@Version,@ScriptHash);
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
