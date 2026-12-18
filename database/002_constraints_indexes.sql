SET NOCOUNT ON;
SET XACT_ABORT ON;
IF DB_NAME() <> N'DiTakel_Training' THROW 51000, 'Wrong database. Select DiTakel_Training explicitly.', 1;
IF OBJECT_ID(N'dbo.SchemaVersions', N'U') IS NULL THROW 51002, 'Run version 001 first.', 1;
DECLARE @Version int = 2;
DECLARE @ScriptHash binary(32) = 0x135280fe8cd416c584fd4df5fd21c1b591cfdec28a02f89c2582e901502038cd;
IF EXISTS (SELECT 1 FROM dbo.SchemaVersions WHERE VersionNo = @Version)
BEGIN
    IF EXISTS (SELECT 1 FROM dbo.SchemaVersions WHERE VersionNo = @Version AND ScriptHash = @ScriptHash) RETURN;
    THROW 51001, 'Schema version 002 hash mismatch. DBA review required.', 1;
END;
IF NOT EXISTS (SELECT 1 FROM dbo.SchemaVersions WHERE VersionNo = 1) THROW 51002, 'Run version 001 first.', 1;

BEGIN TRY
    BEGIN TRANSACTION;
    ALTER TABLE auth.Dealers ADD CONSTRAINT UX_auth_Dealers_Code UNIQUE(Code);
    ALTER TABLE auth.Users ADD CONSTRAINT UX_auth_Users_Phone UNIQUE(Phone);
    CREATE UNIQUE INDEX UX_auth_Users_DealerId ON auth.Users(DealerId) WHERE DealerId IS NOT NULL;
    ALTER TABLE auth.Users ADD CONSTRAINT FK_auth_Users_Dealers FOREIGN KEY(DealerId) REFERENCES auth.Dealers(DealerId);
    ALTER TABLE auth.Users ADD CONSTRAINT CK_auth_Users_RoleDealer CHECK
      (RoleCode IN ('DEALER','SALES_ADMIN','WAREHOUSE') AND ((RoleCode = 'DEALER' AND DealerId IS NOT NULL) OR (RoleCode <> 'DEALER' AND DealerId IS NULL)));
    ALTER TABLE auth.OtpChallenges ADD CONSTRAINT FK_auth_OtpChallenges_Users FOREIGN KEY(UserId) REFERENCES auth.Users(UserId);
    ALTER TABLE auth.OtpChallenges ADD CONSTRAINT CK_auth_OtpChallenges_Attempts CHECK(Attempts BETWEEN 0 AND 5);
    ALTER TABLE auth.OtpChallenges ADD CONSTRAINT CK_auth_OtpChallenges_Expiry CHECK(ExpiresUtc > CreatedUtc);
    CREATE INDEX IX_auth_OtpChallenges_Phone_CreatedUtc ON auth.OtpChallenges(Phone, CreatedUtc);
    CREATE INDEX IX_auth_OtpChallenges_ExpiresUtc ON auth.OtpChallenges(ExpiresUtc);
    CREATE INDEX IX_auth_RateLimitEvents_Scope ON auth.RateLimitEvents(EventKind, ScopeKind, ScopeKey, OccurredUtc);
    ALTER TABLE auth.Sessions ADD CONSTRAINT FK_auth_Sessions_Users FOREIGN KEY(UserId) REFERENCES auth.Users(UserId);
    CREATE INDEX IX_auth_Sessions_UserId ON auth.Sessions(UserId);
    CREATE INDEX IX_auth_Sessions_AbsoluteExpiresUtc ON auth.Sessions(AbsoluteExpiresUtc);

    ALTER TABLE catalog.Products ADD CONSTRAINT UX_catalog_Products_ProductCode UNIQUE(ProductCode);
    CREATE INDEX IX_catalog_Products_IsActive_ProductName ON catalog.Products(IsActive, ProductName);
    ALTER TABLE sales.Orders ADD CONSTRAINT UX_sales_Orders_OrderNo UNIQUE(OrderNo);
    ALTER TABLE sales.Orders ADD CONSTRAINT UX_sales_Orders_Dealer_ClientRequestId UNIQUE(DealerId, ClientRequestId);
    ALTER TABLE sales.Orders ADD CONSTRAINT FK_sales_Orders_Dealers FOREIGN KEY(DealerId) REFERENCES auth.Dealers(DealerId);
    ALTER TABLE sales.Orders ADD CONSTRAINT FK_sales_Orders_Creator FOREIGN KEY(CreatedByUserId) REFERENCES auth.Users(UserId);
    ALTER TABLE sales.Orders ADD CONSTRAINT CK_sales_Orders_TotalQty CHECK(TotalQty BETWEEN 1 AND 19980);
    ALTER TABLE sales.Orders ADD CONSTRAINT CK_sales_Orders_Status CHECK(Status IN ('SUBMITTED','PROCESSING','READY_FOR_FULFILLMENT','PACKING','SHIPPED','DELIVERED','REJECTED'));
    CREATE INDEX IX_sales_Orders_Dealer_CreatedUtc ON sales.Orders(DealerId, CreatedUtc DESC, OrderId DESC);
    CREATE INDEX IX_sales_Orders_Status_UpdatedUtc ON sales.Orders(Status, UpdatedUtc DESC);
    ALTER TABLE sales.OrderItems ADD CONSTRAINT UX_sales_OrderItems_Order_Product UNIQUE(OrderId, ProductId);
    ALTER TABLE sales.OrderItems ADD CONSTRAINT FK_sales_OrderItems_Orders FOREIGN KEY(OrderId) REFERENCES sales.Orders(OrderId);
    ALTER TABLE sales.OrderItems ADD CONSTRAINT FK_sales_OrderItems_Products FOREIGN KEY(ProductId) REFERENCES catalog.Products(ProductId);
    ALTER TABLE sales.OrderItems ADD CONSTRAINT CK_sales_OrderItems_Qty CHECK(Qty BETWEEN 1 AND 999);
    CREATE INDEX IX_sales_OrderItems_ProductId ON sales.OrderItems(ProductId);
    ALTER TABLE sales.OrderHistory ADD CONSTRAINT FK_sales_OrderHistory_Orders FOREIGN KEY(OrderId) REFERENCES sales.Orders(OrderId);
    ALTER TABLE sales.OrderHistory ADD CONSTRAINT FK_sales_OrderHistory_Users FOREIGN KEY(ChangedByUserId) REFERENCES auth.Users(UserId);
    ALTER TABLE sales.OrderHistory ADD CONSTRAINT CK_sales_OrderHistory_Status CHECK
      ((FromStatus IS NULL AND ToStatus = 'SUBMITTED') OR (FromStatus = 'SUBMITTED' AND ToStatus IN ('PROCESSING','REJECTED')) OR
       (FromStatus = 'PROCESSING' AND ToStatus IN ('READY_FOR_FULFILLMENT','REJECTED')) OR
       (FromStatus = 'READY_FOR_FULFILLMENT' AND ToStatus = 'PACKING') OR (FromStatus = 'PACKING' AND ToStatus = 'SHIPPED') OR
       (FromStatus = 'SHIPPED' AND ToStatus = 'DELIVERED'));
    CREATE INDEX IX_sales_OrderHistory_Order_History ON sales.OrderHistory(OrderId, HistoryId);
    ALTER TABLE logistics.Shipments ADD CONSTRAINT UX_logistics_Shipments_OrderId UNIQUE(OrderId);
    ALTER TABLE logistics.Shipments ADD CONSTRAINT UX_logistics_Shipments_TrackingNo UNIQUE(TrackingNo);
    ALTER TABLE logistics.Shipments ADD CONSTRAINT FK_logistics_Shipments_Orders FOREIGN KEY(OrderId) REFERENCES sales.Orders(OrderId);
    ALTER TABLE logistics.Shipments ADD CONSTRAINT FK_logistics_Shipments_ShippedBy FOREIGN KEY(ShippedByUserId) REFERENCES auth.Users(UserId);
    ALTER TABLE logistics.Shipments ADD CONSTRAINT FK_logistics_Shipments_DeliveredBy FOREIGN KEY(DeliveredByUserId) REFERENCES auth.Users(UserId);
    ALTER TABLE logistics.Shipments ADD CONSTRAINT CK_logistics_Shipments_Delivery CHECK
      ((DeliveredByUserId IS NULL AND DeliveredUtc IS NULL) OR (DeliveredByUserId IS NOT NULL AND DeliveredUtc IS NOT NULL AND DeliveredUtc >= ShippedUtc));
    ALTER TABLE audit.Events ADD CONSTRAINT FK_audit_Events_Actor FOREIGN KEY(ActorUserId) REFERENCES auth.Users(UserId);
    CREATE INDEX IX_audit_Events_Resource_CreatedUtc ON audit.Events(ResourceType, ResourceId, CreatedUtc);
    CREATE INDEX IX_audit_Events_CreatedUtc ON audit.Events(CreatedUtc);
    INSERT dbo.SchemaVersions(VersionNo, ScriptHash) VALUES (@Version, @ScriptHash);
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
