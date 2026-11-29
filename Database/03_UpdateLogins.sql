-- =============================================================
-- OxtaPark – Update employee logins and passwords to simple values
-- =============================================================
USE OxtaParkDB;
GO

UPDATE Employees SET
    Login        = 'admin',
    PasswordHash = CONVERT(NVARCHAR(256), HASHBYTES('SHA2_256', N'admin123'), 2)
WHERE EmployeeID = 'ID 103';  -- Федоров (Администратор)

UPDATE Employees SET
    Login        = 'senior',
    PasswordHash = CONVERT(NVARCHAR(256), HASHBYTES('SHA2_256', N'senior123'), 2)
WHERE EmployeeID = 'ID 104';  -- Миронов (Старший смены)

UPDATE Employees SET
    Login        = 'seller',
    PasswordHash = CONVERT(NVARCHAR(256), HASHBYTES('SHA2_256', N'seller123'), 2)
WHERE EmployeeID = 'ID 101';  -- Иванов (Продавец)

-- Update LoginHistory to reflect new logins
UPDATE LoginHistory SET Login = 'admin'  WHERE EmployeeID = 'ID 103';
UPDATE LoginHistory SET Login = 'senior' WHERE EmployeeID = 'ID 104';
UPDATE LoginHistory SET Login = 'seller' WHERE EmployeeID = 'ID 101';
GO
