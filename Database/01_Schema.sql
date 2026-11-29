-- =============================================================
-- OxtaPark Rental Information System
-- Database Schema Script
-- =============================================================
USE OxtaParkDB;
GO

-- -------------------------------------------------------
-- Roles (справочник ролей)
-- -------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Roles')
CREATE TABLE Roles (
    RoleID   INT           NOT NULL PRIMARY KEY,
    RoleName NVARCHAR(50)  NOT NULL
);
GO

-- -------------------------------------------------------
-- Employees (сотрудники)
-- -------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Employees')
CREATE TABLE Employees (
    EmployeeID      NVARCHAR(20)  NOT NULL PRIMARY KEY,  -- e.g. "ID 101"
    RoleID          INT           NOT NULL REFERENCES Roles(RoleID),
    FullName        NVARCHAR(150) NOT NULL,
    Login           NVARCHAR(100) NOT NULL UNIQUE,
    PasswordHash    NVARCHAR(256) NOT NULL,              -- SHA-256 hex
    Photo           VARBINARY(MAX) NULL,
    IsBlocked       BIT           NOT NULL DEFAULT 0,
    FailedAttempts  INT           NOT NULL DEFAULT 0
);
GO

-- -------------------------------------------------------
-- LoginHistory (история входов)
-- -------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'LoginHistory')
CREATE TABLE LoginHistory (
    LogID        INT           NOT NULL PRIMARY KEY IDENTITY(1,1),
    EmployeeID   NVARCHAR(20)  NOT NULL REFERENCES Employees(EmployeeID),
    Login        NVARCHAR(100) NOT NULL,
    LoginTime    DATETIME      NOT NULL DEFAULT GETDATE(),
    LoginResult  NVARCHAR(20)  NOT NULL   -- 'Успешно' / 'Неуспешно'
);
GO

-- -------------------------------------------------------
-- Clients (клиенты)
-- -------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Clients')
CREATE TABLE Clients (
    ClientCode      NVARCHAR(20)  NOT NULL PRIMARY KEY,  -- e.g. "45462526"
    FullName        NVARCHAR(150) NOT NULL,
    PassportData    NVARCHAR(100) NOT NULL,
    BirthDate       DATE          NOT NULL,
    Address         NVARCHAR(255) NOT NULL,
    Email           NVARCHAR(150) NOT NULL,
    Phone           NVARCHAR(30)  NULL
);
GO

-- -------------------------------------------------------
-- Services (услуги)
-- -------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Services')
CREATE TABLE Services (
    ServiceID   INT           NOT NULL PRIMARY KEY,
    ServiceName NVARCHAR(200) NOT NULL,
    ServiceCode NVARCHAR(50)  NOT NULL UNIQUE,
    PricePerHour DECIMAL(10,2) NOT NULL
);
GO

-- -------------------------------------------------------
-- Orders (заказы)
-- -------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Orders')
CREATE TABLE Orders (
    OrderID         INT           NOT NULL PRIMARY KEY IDENTITY(1,1),
    OrderCode       NVARCHAR(50)  NOT NULL UNIQUE,
    CreatedDate     DATE          NOT NULL,
    CreatedTime     TIME          NOT NULL,
    ClientCode      NVARCHAR(20)  NOT NULL REFERENCES Clients(ClientCode),
    Status          NVARCHAR(50)  NOT NULL DEFAULT N'Новая',  -- Новая / В прокате / Закрыта
    ClosedDate      DATE          NULL,
    RentalMinutes   INT           NOT NULL DEFAULT 0,
    EmployeeID      NVARCHAR(20)  NULL REFERENCES Employees(EmployeeID)
);
GO

-- -------------------------------------------------------
-- OrderServices (состав заказа — M:N)
-- -------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'OrderServices')
CREATE TABLE OrderServices (
    OrderServiceID INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    OrderID        INT NOT NULL REFERENCES Orders(OrderID),
    ServiceID      INT NOT NULL REFERENCES Services(ServiceID)
);
GO
