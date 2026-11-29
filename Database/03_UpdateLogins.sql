-- =============================================================
-- OxtaPark – Simple login credentials (hashes computed via UTF-8 SHA-256)
-- =============================================================
USE OxtaParkDB;
GO

-- admin / admin123
UPDATE Employees SET
    Login        = 'admin',
    PasswordHash = '240BE518FABD2724DDB6F04EEB1DA5967448D7E831C08C8FA822809F74C720A9',
    FailedAttempts = 0, IsBlocked = 0
WHERE EmployeeID = 'ID 103';

-- senior / senior123
UPDATE Employees SET
    Login        = 'senior',
    PasswordHash = '81ABD2F710A898B08485EAD1F1F8D0A7E9C56BEA65379353EFF61A4253EC708B',
    FailedAttempts = 0, IsBlocked = 0
WHERE EmployeeID = 'ID 104';

-- seller / seller123
UPDATE Employees SET
    Login        = 'seller',
    PasswordHash = '2A76110D06BCC4FD437337B984131CFA82DB9F792E3E2340ACEF9F3066B264E0',
    FailedAttempts = 0, IsBlocked = 0
WHERE EmployeeID = 'ID 101';

UPDATE LoginHistory SET Login = 'admin'  WHERE EmployeeID = 'ID 103';
UPDATE LoginHistory SET Login = 'senior' WHERE EmployeeID = 'ID 104';
UPDATE LoginHistory SET Login = 'seller' WHERE EmployeeID = 'ID 101';
GO
