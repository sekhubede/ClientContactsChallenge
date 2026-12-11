/*
    Clients & Contacts challenge: database schema (SQL Server 2019+).

    Safe to run more than once: each object is created only if it does not exist yet,
    so existing data is kept.

    Run (from any folder; quote the path because it may contain spaces):
        sqlcmd -S . -E -C -b -i "C:\Users\Michael\Downloads\Challenge\ClientContactsChallenge\database\schema.sql"

        -S .   server: the default SQL Server instance on this machine
        -E     Windows authentication (your Windows login, no password)
        -C     trust the server's self-signed TLS certificate (needed by sqlcmd 18+)
        -b     stop and return a non-zero exit code on the first error
        -i     the script file to run
*/

IF DB_ID(N'ClientContactsChallenge') IS NULL
    CREATE DATABASE ClientContactsChallenge;
GO

USE ClientContactsChallenge;
GO

/* ---------- Clients ---------- */
IF OBJECT_ID(N'dbo.Clients', N'U') IS NULL
CREATE TABLE dbo.Clients (
    ClientId   INT IDENTITY(1,1) NOT NULL,
    Name       NVARCHAR(150)     NOT NULL,
    ClientCode CHAR(6)           NOT NULL,
    CreatedAt  DATETIME2(0)      NOT NULL CONSTRAINT DF_Clients_CreatedAt DEFAULT SYSUTCDATETIME(),

    CONSTRAINT PK_Clients PRIMARY KEY CLUSTERED (ClientId),
    CONSTRAINT UQ_Clients_ClientCode UNIQUE NONCLUSTERED (ClientCode),
    CONSTRAINT CK_Clients_Name_NotBlank CHECK (LEN(Name) > 0),
    CONSTRAINT CK_Clients_ClientCode_Format CHECK (
        ClientCode COLLATE Latin1_General_BIN2 LIKE '[A-Z][A-Z][A-Z][0-9][0-9][0-9]'
    ),

    -- Client list: ORDER BY Name, showing ClientCode.
    INDEX IX_Clients_Name NONCLUSTERED (Name) INCLUDE (ClientCode)
);
GO

/* ---------- Contacts ---------- */
IF OBJECT_ID(N'dbo.Contacts', N'U') IS NULL
CREATE TABLE dbo.Contacts (
    ContactId INT IDENTITY(1,1) NOT NULL,
    Name      NVARCHAR(100)     NOT NULL,
    Surname   NVARCHAR(100)     NOT NULL,
    Email     NVARCHAR(254)     NOT NULL,
    CreatedAt DATETIME2(0)      NOT NULL CONSTRAINT DF_Contacts_CreatedAt DEFAULT SYSUTCDATETIME(),

    CONSTRAINT PK_Contacts PRIMARY KEY CLUSTERED (ContactId),
    CONSTRAINT UQ_Contacts_Email UNIQUE NONCLUSTERED (Email),
    CONSTRAINT CK_Contacts_Name_NotBlank    CHECK (LEN(Name) > 0),
    CONSTRAINT CK_Contacts_Surname_NotBlank CHECK (LEN(Surname) > 0),
    CONSTRAINT CK_Contacts_Email_Shape      CHECK (Email LIKE '_%@_%._%'),

    -- Contact list: ORDER BY Surname, Name, showing Email.
    INDEX IX_Contacts_Surname_Name NONCLUSTERED (Surname, Name) INCLUDE (Email)
);
GO

/* ---------- ClientContacts (many-to-many link) ---------- */
IF OBJECT_ID(N'dbo.ClientContacts', N'U') IS NULL
CREATE TABLE dbo.ClientContacts (
    ClientId  INT          NOT NULL,
    ContactId INT          NOT NULL,
    LinkedAt  DATETIME2(0) NOT NULL CONSTRAINT DF_ClientContacts_LinkedAt DEFAULT SYSUTCDATETIME(),

    -- One row per pair: the same contact cannot be linked to the same client twice.
    -- Clustered on (ClientId, ContactId), so "contacts of client X" is a range seek.
    CONSTRAINT PK_ClientContacts PRIMARY KEY CLUSTERED (ClientId, ContactId),

    -- Deleting a client or contact removes its links, never the other side.
    CONSTRAINT FK_ClientContacts_Clients  FOREIGN KEY (ClientId)
        REFERENCES dbo.Clients (ClientId)   ON DELETE CASCADE,
    CONSTRAINT FK_ClientContacts_Contacts FOREIGN KEY (ContactId)
        REFERENCES dbo.Contacts (ContactId) ON DELETE CASCADE,

    -- "Clients of contact X". ClientId is carried automatically as the clustered key.
    INDEX IX_ClientContacts_ContactId NONCLUSTERED (ContactId)
);
GO
