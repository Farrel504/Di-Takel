SET NOCOUNT ON;
IF DB_NAME() <> N'DiTakel_Training' THROW 51000, 'Wrong database. Select DiTakel_Training explicitly.', 1;
IF (SELECT COUNT(*) FROM dbo.SchemaVersions WHERE VersionNo IN (1,2,3)) <> 3
    THROW 51002, 'Required schema/seed versions are incomplete.', 1;
DECLARE @ExpectedTables int = 11;
DECLARE @ActualTables int = (SELECT COUNT(*) FROM (VALUES
    ('auth','Dealers'),('auth','Users'),('auth','OtpChallenges'),('auth','RateLimitEvents'),('auth','Sessions'),
    ('catalog','Products'),('sales','Orders'),('sales','OrderItems'),('sales','OrderHistory'),('logistics','Shipments'),('audit','Events')) required(SchemaName,TableName)
    WHERE OBJECT_ID(QUOTENAME(SchemaName)+'.'+QUOTENAME(TableName),'U') IS NOT NULL);
IF @ActualTables <> @ExpectedTables THROW 51004, 'Schema verification failed: required tables are missing.', 1;
IF (SELECT COUNT(*) FROM auth.Users WHERE IsActive=1) <> 6 THROW 51004, 'Synthetic account verification failed.', 1;
IF (SELECT COUNT(*) FROM catalog.Products WHERE ProductCode LIKE 'SIM-P0%') <> 6 THROW 51004, 'Synthetic product verification failed.', 1;
SELECT N'READY' AS VerificationStatus, @ActualTables AS RequiredTables,
       (SELECT COUNT(*) FROM auth.Users WHERE IsActive=1) AS SyntheticAccounts,
       (SELECT COUNT(*) FROM catalog.Products WHERE ProductCode LIKE 'SIM-P0%') AS SyntheticProducts,
       (SELECT COUNT(*) FROM sales.Orders) AS ExistingTrainingOrders;
