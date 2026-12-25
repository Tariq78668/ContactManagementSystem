-- Creates the CMS database this app reads from, with a few departments to choose from.
-- Safe to run more than once: it only adds what is missing.
IF DB_ID(N'CMS') IS NULL
    CREATE DATABASE CMS;
GO

USE CMS;
GO

IF OBJECT_ID(N'dbo.tblDepartment') IS NULL
    CREATE TABLE dbo.tblDepartment
    (
        DepartmentID   int IDENTITY (1, 1) NOT NULL CONSTRAINT PK_tblDepartment PRIMARY KEY,
        DepartmentName varchar(50) NOT NULL
    );
GO

IF OBJECT_ID(N'dbo.tblEmployee') IS NULL
    CREATE TABLE dbo.tblEmployee
    (
        EmpID        int IDENTITY (1, 1) NOT NULL CONSTRAINT PK_tblEmployee PRIMARY KEY,
        EmpName      varchar(50) NOT NULL,
        EmpAddress   varchar(50) NOT NULL,
        EmpContact   varchar(50) NOT NULL,
        DepartmentID int NOT NULL CONSTRAINT FK_tblEmployee_tblDepartment REFERENCES dbo.tblDepartment (DepartmentID),
        EmpImage     varchar(max) NULL,
        IsDeleted    bit NULL
    );
GO

IF OBJECT_ID(N'dbo.[User]') IS NULL
    CREATE TABLE dbo.[User]
    (
        UserID          int IDENTITY (1, 1) NOT NULL CONSTRAINT PK_User PRIMARY KEY,
        FirstName       varchar(50) NOT NULL,
        LastName        varchar(50) NOT NULL,
        EmailID         varchar(50) NOT NULL CONSTRAINT UQ_User_EmailID UNIQUE,
        Password        nvarchar(max) NOT NULL,
        IsEmailVerified bit NOT NULL,
        ActivationCode  uniqueidentifier NOT NULL
    );
GO

IF NOT EXISTS (SELECT 1 FROM dbo.tblDepartment)
    INSERT INTO dbo.tblDepartment (DepartmentName) VALUES ('Finance'), ('IT'), ('Sales');
GO
