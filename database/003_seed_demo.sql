SET NOCOUNT ON;
SET XACT_ABORT ON;
IF DB_NAME() <> N'DiTakel_Training' THROW 51000, 'Wrong database. Select DiTakel_Training explicitly.', 1;
IF OBJECT_ID(N'dbo.SchemaVersions', N'U') IS NULL OR (SELECT COUNT(*) FROM dbo.SchemaVersions WHERE VersionNo IN (1,2)) <> 2
    THROW 51002, 'Run versions 001 and 002 first.', 1;
DECLARE @Version int = 3;
DECLARE @ScriptHash binary(32) = 0xf6011b0cc908dfd95a9550cb79a6a5006182543eaaceacbe07317945caae2942;
IF EXISTS (SELECT 1 FROM dbo.SchemaVersions WHERE VersionNo = @Version)
BEGIN
    IF EXISTS (SELECT 1 FROM dbo.SchemaVersions WHERE VersionNo = @Version AND ScriptHash = @ScriptHash) RETURN;
    THROW 51001, 'Schema version 003 hash mismatch. DBA review required.', 1;
END;

BEGIN TRY
    BEGIN TRANSACTION;
    IF EXISTS (SELECT 1 FROM auth.Dealers WHERE Code = 'DLR-A' AND (Name <> N'Dealer Aurora Simulasi' OR Address <> N'Blok Simulasi A-01, Kota Latihan' OR IsActive <> 1)) OR
       EXISTS (SELECT 1 FROM auth.Dealers WHERE Code = 'DLR-B' AND (Name <> N'Dealer Bintang Simulasi' OR Address <> N'Blok Simulasi B-02, Kota Latihan' OR IsActive <> 1))
        THROW 51003, 'Existing demo dealer differs from expected seed; DBA review required.', 1;
    IF NOT EXISTS (SELECT 1 FROM auth.Dealers WHERE Code = 'DLR-A') INSERT auth.Dealers(Code,Name,Address,IsActive) VALUES('DLR-A',N'Dealer Aurora Simulasi',N'Blok Simulasi A-01, Kota Latihan',1);
    IF NOT EXISTS (SELECT 1 FROM auth.Dealers WHERE Code = 'DLR-B') INSERT auth.Dealers(Code,Name,Address,IsActive) VALUES('DLR-B',N'Dealer Bintang Simulasi',N'Blok Simulasi B-02, Kota Latihan',1);

    IF EXISTS (SELECT 1 FROM auth.Users WHERE Phone = '+12025550101' AND (DisplayName <> N'Dealer Demo A' OR RoleCode <> 'DEALER' OR DealerId <> (SELECT DealerId FROM auth.Dealers WHERE Code = 'DLR-A') OR IsActive <> 1)) OR
       EXISTS (SELECT 1 FROM auth.Users WHERE Phone = '+12025550102' AND (DisplayName <> N'Dealer Demo B' OR RoleCode <> 'DEALER' OR DealerId <> (SELECT DealerId FROM auth.Dealers WHERE Code = 'DLR-B') OR IsActive <> 1)) OR
       EXISTS (SELECT 1 FROM auth.Users WHERE Phone = '+12025550103' AND (DisplayName <> N'Sales Demo A' OR RoleCode <> 'SALES_ADMIN' OR DealerId IS NOT NULL OR IsActive <> 1)) OR
       EXISTS (SELECT 1 FROM auth.Users WHERE Phone = '+12025550104' AND (DisplayName <> N'Sales Demo B' OR RoleCode <> 'SALES_ADMIN' OR DealerId IS NOT NULL OR IsActive <> 1)) OR
       EXISTS (SELECT 1 FROM auth.Users WHERE Phone = '+12025550105' AND (DisplayName <> N'Gudang Demo A' OR RoleCode <> 'WAREHOUSE' OR DealerId IS NOT NULL OR IsActive <> 1)) OR
       EXISTS (SELECT 1 FROM auth.Users WHERE Phone = '+12025550106' AND (DisplayName <> N'Gudang Demo B' OR RoleCode <> 'WAREHOUSE' OR DealerId IS NOT NULL OR IsActive <> 1))
        THROW 51003, 'Existing demo account differs from expected seed; DBA review required.', 1;
    IF NOT EXISTS (SELECT 1 FROM auth.Users WHERE Phone = '+12025550101') INSERT auth.Users(Phone,DisplayName,RoleCode,DealerId,IsActive,CreatedUtc) VALUES('+12025550101',N'Dealer Demo A','DEALER',(SELECT DealerId FROM auth.Dealers WHERE Code='DLR-A'),1,SYSUTCDATETIME());
    IF NOT EXISTS (SELECT 1 FROM auth.Users WHERE Phone = '+12025550102') INSERT auth.Users(Phone,DisplayName,RoleCode,DealerId,IsActive,CreatedUtc) VALUES('+12025550102',N'Dealer Demo B','DEALER',(SELECT DealerId FROM auth.Dealers WHERE Code='DLR-B'),1,SYSUTCDATETIME());
    IF NOT EXISTS (SELECT 1 FROM auth.Users WHERE Phone = '+12025550103') INSERT auth.Users(Phone,DisplayName,RoleCode,DealerId,IsActive,CreatedUtc) VALUES('+12025550103',N'Sales Demo A','SALES_ADMIN',NULL,1,SYSUTCDATETIME());
    IF NOT EXISTS (SELECT 1 FROM auth.Users WHERE Phone = '+12025550104') INSERT auth.Users(Phone,DisplayName,RoleCode,DealerId,IsActive,CreatedUtc) VALUES('+12025550104',N'Sales Demo B','SALES_ADMIN',NULL,1,SYSUTCDATETIME());
    IF NOT EXISTS (SELECT 1 FROM auth.Users WHERE Phone = '+12025550105') INSERT auth.Users(Phone,DisplayName,RoleCode,DealerId,IsActive,CreatedUtc) VALUES('+12025550105',N'Gudang Demo A','WAREHOUSE',NULL,1,SYSUTCDATETIME());
    IF NOT EXISTS (SELECT 1 FROM auth.Users WHERE Phone = '+12025550106') INSERT auth.Users(Phone,DisplayName,RoleCode,DealerId,IsActive,CreatedUtc) VALUES('+12025550106',N'Gudang Demo B','WAREHOUSE',NULL,1,SYSUTCDATETIME());

    IF EXISTS (SELECT 1 FROM (VALUES ('SIM-P01',N'Produk Simulasi Alpha',N'BOX',CONVERT(bit,1)),
       ('SIM-P02',N'Produk Simulasi Beta',N'PCS',CONVERT(bit,1)),('SIM-P03',N'Produk Simulasi Gamma',N'PACK',CONVERT(bit,1)),
       ('SIM-P04',N'Produk Simulasi Delta',N'BOX',CONVERT(bit,1)),('SIM-P05',N'Produk Simulasi Epsilon',N'PCS',CONVERT(bit,1)),
       ('SIM-P06',N'Produk Simulasi Nonaktif',N'PCS',CONVERT(bit,0))) expected(ProductCode,ProductName,Unit,IsActive)
       JOIN catalog.Products p ON p.ProductCode=expected.ProductCode
       WHERE p.ProductName<>expected.ProductName OR p.Unit<>expected.Unit OR p.IsActive<>expected.IsActive)
        THROW 51003, 'Existing synthetic product differs from expected seed; DBA review required.', 1;
    IF NOT EXISTS (SELECT 1 FROM catalog.Products WHERE ProductCode='SIM-P01') INSERT catalog.Products(ProductCode,ProductName,Unit,Description,IsActive) VALUES('SIM-P01',N'Produk Simulasi Alpha',N'BOX',NULL,1);
    IF NOT EXISTS (SELECT 1 FROM catalog.Products WHERE ProductCode='SIM-P02') INSERT catalog.Products(ProductCode,ProductName,Unit,Description,IsActive) VALUES('SIM-P02',N'Produk Simulasi Beta',N'PCS',NULL,1);
    IF NOT EXISTS (SELECT 1 FROM catalog.Products WHERE ProductCode='SIM-P03') INSERT catalog.Products(ProductCode,ProductName,Unit,Description,IsActive) VALUES('SIM-P03',N'Produk Simulasi Gamma',N'PACK',NULL,1);
    IF NOT EXISTS (SELECT 1 FROM catalog.Products WHERE ProductCode='SIM-P04') INSERT catalog.Products(ProductCode,ProductName,Unit,Description,IsActive) VALUES('SIM-P04',N'Produk Simulasi Delta',N'BOX',NULL,1);
    IF NOT EXISTS (SELECT 1 FROM catalog.Products WHERE ProductCode='SIM-P05') INSERT catalog.Products(ProductCode,ProductName,Unit,Description,IsActive) VALUES('SIM-P05',N'Produk Simulasi Epsilon',N'PCS',NULL,1);
    IF NOT EXISTS (SELECT 1 FROM catalog.Products WHERE ProductCode='SIM-P06') INSERT catalog.Products(ProductCode,ProductName,Unit,Description,IsActive) VALUES('SIM-P06',N'Produk Simulasi Nonaktif',N'PCS',NULL,0);

    INSERT dbo.SchemaVersions(VersionNo,ScriptHash) VALUES(@Version,@ScriptHash);
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
