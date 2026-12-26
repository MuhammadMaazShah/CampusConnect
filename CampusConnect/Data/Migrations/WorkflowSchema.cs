namespace CampusConnect.Data.Migrations;

internal static class WorkflowSchema
{
    public const string Up = """
        IF OBJECT_ID(N'dbo.Categories', N'U') IS NULL
        BEGIN
            CREATE TABLE dbo.Categories (Id int IDENTITY PRIMARY KEY, Name nvarchar(50) NOT NULL, Icon nvarchar(50) NOT NULL);
            CREATE UNIQUE INDEX IX_Categories_Name ON dbo.Categories(Name);
        END;
        IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
        BEGIN
            CREATE TABLE dbo.Users (Id int IDENTITY PRIMARY KEY, FullName nvarchar(100) NOT NULL, Email nvarchar(150) NOT NULL, StudentId nvarchar(30) NOT NULL, Phone nvarchar(20) NULL, Department nvarchar(100) NULL, PasswordHash nvarchar(max) NOT NULL, Role nvarchar(20) NOT NULL, IsActive bit NOT NULL, CreatedAt datetime2 NOT NULL);
            CREATE UNIQUE INDEX IX_Users_Email ON dbo.Users(Email);
            CREATE UNIQUE INDEX IX_Users_StudentId ON dbo.Users(StudentId);
        END;
        IF OBJECT_ID(N'dbo.Items', N'U') IS NULL
        BEGIN
            CREATE TABLE dbo.Items (Id int IDENTITY PRIMARY KEY, Title nvarchar(100) NOT NULL, Description nvarchar(1000) NOT NULL, Type nvarchar(10) NOT NULL, CategoryId int NOT NULL, Location nvarchar(150) NOT NULL, DateOccurred datetime2 NOT NULL, ImagePath nvarchar(200) NULL, Status nvarchar(20) NOT NULL, VerificationQuestion nvarchar(200) NULL, VerificationAnswer nvarchar(200) NULL, ReportedById int NOT NULL, CreatedAt datetime2 NOT NULL, CONSTRAINT FK_Items_Categories_CategoryId FOREIGN KEY(CategoryId) REFERENCES dbo.Categories(Id), CONSTRAINT FK_Items_Users_ReportedById FOREIGN KEY(ReportedById) REFERENCES dbo.Users(Id));
            CREATE INDEX IX_Items_CategoryId ON dbo.Items(CategoryId);
            CREATE INDEX IX_Items_ReportedById ON dbo.Items(ReportedById);
        END;
        IF OBJECT_ID(N'dbo.ItemClaims', N'U') IS NULL
        BEGIN
            CREATE TABLE dbo.ItemClaims (Id int IDENTITY PRIMARY KEY, ItemId int NOT NULL, ClaimantId int NOT NULL, Message nvarchar(1000) NOT NULL, VerificationAnswer nvarchar(200) NULL, Status nvarchar(20) NOT NULL, AdminNote nvarchar(500) NULL, ReviewedById int NULL, CompletedById int NULL, CreatedAt datetime2 NOT NULL, ReviewedAt datetime2 NULL, CompletedAt datetime2 NULL, CONSTRAINT FK_ItemClaims_Items_ItemId FOREIGN KEY(ItemId) REFERENCES dbo.Items(Id) ON DELETE CASCADE, CONSTRAINT FK_ItemClaims_Users_ClaimantId FOREIGN KEY(ClaimantId) REFERENCES dbo.Users(Id));
            CREATE INDEX IX_ItemClaims_ClaimantId ON dbo.ItemClaims(ClaimantId);
            CREATE INDEX IX_ItemClaims_ItemId ON dbo.ItemClaims(ItemId);
        END;
        IF OBJECT_ID(N'dbo.Notifications', N'U') IS NULL
        BEGIN
            CREATE TABLE dbo.Notifications (Id int IDENTITY PRIMARY KEY, UserId int NOT NULL, Message nvarchar(300) NOT NULL, Url nvarchar(200) NULL, IsRead bit NOT NULL, CreatedAt datetime2 NOT NULL, CONSTRAINT FK_Notifications_Users_UserId FOREIGN KEY(UserId) REFERENCES dbo.Users(Id) ON DELETE CASCADE);
            CREATE INDEX IX_Notifications_UserId ON dbo.Notifications(UserId);
        END;
        IF COL_LENGTH(N'dbo.Users', N'Department') IS NULL ALTER TABLE dbo.Users ADD Department nvarchar(100) NULL;
        IF COL_LENGTH(N'dbo.ItemClaims', N'ReviewedById') IS NULL ALTER TABLE dbo.ItemClaims ADD ReviewedById int NULL;
        IF COL_LENGTH(N'dbo.ItemClaims', N'CompletedById') IS NULL ALTER TABLE dbo.ItemClaims ADD CompletedById int NULL;
        IF COL_LENGTH(N'dbo.ItemClaims', N'CompletedAt') IS NULL ALTER TABLE dbo.ItemClaims ADD CompletedAt datetime2 NULL;
        IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_ItemClaims_Users_ReviewedById') ALTER TABLE dbo.ItemClaims ADD CONSTRAINT FK_ItemClaims_Users_ReviewedById FOREIGN KEY(ReviewedById) REFERENCES dbo.Users(Id);
        IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_ItemClaims_Users_CompletedById') ALTER TABLE dbo.ItemClaims ADD CONSTRAINT FK_ItemClaims_Users_CompletedById FOREIGN KEY(CompletedById) REFERENCES dbo.Users(Id);
        IF OBJECT_ID(N'dbo.ItemAudits', N'U') IS NULL
        BEGIN
            CREATE TABLE dbo.ItemAudits (Id int IDENTITY PRIMARY KEY, ItemId int NOT NULL, ActorId int NOT NULL, Action nvarchar(100) NOT NULL, Details nvarchar(1000) NULL, CreatedAt datetime2 NOT NULL, CONSTRAINT FK_ItemAudits_Items_ItemId FOREIGN KEY(ItemId) REFERENCES dbo.Items(Id) ON DELETE CASCADE, CONSTRAINT FK_ItemAudits_Users_ActorId FOREIGN KEY(ActorId) REFERENCES dbo.Users(Id));
            CREATE INDEX IX_ItemAudits_ItemId ON dbo.ItemAudits(ItemId);
            CREATE INDEX IX_ItemAudits_ActorId ON dbo.ItemAudits(ActorId);
        END;
        IF OBJECT_ID(N'dbo.AbuseReports', N'U') IS NULL
        BEGIN
            CREATE TABLE dbo.AbuseReports (Id int IDENTITY PRIMARY KEY, ItemId int NOT NULL, ReporterId int NOT NULL, Details nvarchar(1000) NOT NULL, Status nvarchar(20) NOT NULL, ReviewedById int NULL, ReviewNote nvarchar(500) NULL, CreatedAt datetime2 NOT NULL, ReviewedAt datetime2 NULL, CONSTRAINT FK_AbuseReports_Items_ItemId FOREIGN KEY(ItemId) REFERENCES dbo.Items(Id) ON DELETE CASCADE, CONSTRAINT FK_AbuseReports_Users_ReporterId FOREIGN KEY(ReporterId) REFERENCES dbo.Users(Id), CONSTRAINT FK_AbuseReports_Users_ReviewedById FOREIGN KEY(ReviewedById) REFERENCES dbo.Users(Id));
            CREATE INDEX IX_AbuseReports_ItemId ON dbo.AbuseReports(ItemId);
            CREATE INDEX IX_AbuseReports_ReporterId ON dbo.AbuseReports(ReporterId);
            CREATE INDEX IX_AbuseReports_ReviewedById ON dbo.AbuseReports(ReviewedById);
        END;
        IF EXISTS (SELECT ItemId FROM dbo.ItemClaims WHERE Status = N'Approved' GROUP BY ItemId HAVING COUNT(*) > 1) THROW 51000, 'Multiple approved claims exist for an item; resolve them before applying this migration.', 1;
        IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_ItemClaims_ItemId' AND object_id = OBJECT_ID(N'dbo.ItemClaims')) DROP INDEX IX_ItemClaims_ItemId ON dbo.ItemClaims;
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_ItemClaims_ItemId_Approved' AND object_id = OBJECT_ID(N'dbo.ItemClaims')) CREATE UNIQUE INDEX IX_ItemClaims_ItemId_Approved ON dbo.ItemClaims(ItemId) WHERE Status = N'Approved';
        """;

    public const string Down = """
        DROP TABLE IF EXISTS dbo.AbuseReports;
        DROP TABLE IF EXISTS dbo.ItemAudits;
        IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_ItemClaims_ItemId_Approved' AND object_id = OBJECT_ID(N'dbo.ItemClaims')) DROP INDEX IX_ItemClaims_ItemId_Approved ON dbo.ItemClaims;
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_ItemClaims_ItemId' AND object_id = OBJECT_ID(N'dbo.ItemClaims')) CREATE INDEX IX_ItemClaims_ItemId ON dbo.ItemClaims(ItemId);
        IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_ItemClaims_Users_ReviewedById') ALTER TABLE dbo.ItemClaims DROP CONSTRAINT FK_ItemClaims_Users_ReviewedById;
        IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_ItemClaims_Users_CompletedById') ALTER TABLE dbo.ItemClaims DROP CONSTRAINT FK_ItemClaims_Users_CompletedById;
        IF COL_LENGTH(N'dbo.ItemClaims', N'ReviewedById') IS NOT NULL ALTER TABLE dbo.ItemClaims DROP COLUMN ReviewedById;
        IF COL_LENGTH(N'dbo.ItemClaims', N'CompletedById') IS NOT NULL ALTER TABLE dbo.ItemClaims DROP COLUMN CompletedById;
        IF COL_LENGTH(N'dbo.ItemClaims', N'CompletedAt') IS NOT NULL ALTER TABLE dbo.ItemClaims DROP COLUMN CompletedAt;
        IF COL_LENGTH(N'dbo.Users', N'Department') IS NOT NULL ALTER TABLE dbo.Users DROP COLUMN Department;
        """;
}
