-- SupportDesk Database Setup

IF DB_ID('SupportDeskDB') IS NULL
BEGIN
    CREATE DATABASE SupportDeskDB;
END;
GO

USE SupportDeskDB;
GO

IF OBJECT_ID('dbo.Tickets', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Tickets
    (
        TicketID INT IDENTITY(1,1) PRIMARY KEY,
        Subject NVARCHAR(200) NOT NULL,
        Description NVARCHAR(MAX) NOT NULL,
        Priority NVARCHAR(20) NOT NULL,
        AssignedTo NVARCHAR(100) NOT NULL,
        Status NVARCHAR(20) NOT NULL DEFAULT 'Open',
        CreatedDate DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        ResolutionNotes NVARCHAR(MAX) NULL
    );
END;
GO
