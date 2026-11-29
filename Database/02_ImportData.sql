-- =============================================================
-- OxtaPark – Seed / Import Data
-- =============================================================
USE OxtaParkDB;
GO

-- -------------------------------------------------------
-- Roles
-- -------------------------------------------------------
MERGE Roles AS tgt
USING (VALUES
    (1, N'Продавец'),
    (2, N'Старший смены'),
    (3, N'Администратор')
) AS src(RoleID, RoleName)
ON tgt.RoleID = src.RoleID
WHEN NOT MATCHED THEN INSERT(RoleID, RoleName) VALUES(src.RoleID, src.RoleName);
GO

-- -------------------------------------------------------
-- Employees (passwords stored as SHA-256 hex of plain text)
-- Plain passwords from import file are hashed by the app on
-- first real login; for seeding we store the hash directly.
-- Here we pre-compute HASHBYTES('SHA2_256', password) expressed
-- as a fixed hex string so the script is self-contained.
-- -------------------------------------------------------
MERGE Employees AS tgt
USING (VALUES
    (N'ID 101', 1, N'Иванов Иван Иванович',         N'Ivanov@namecomp.ru',      CONVERT(NVARCHAR(256), HASHBYTES('SHA2_256', N'2L6KZG'),   2), 0, 0),
    (N'ID 102', 1, N'Петров Петр Петрович',          N'petrov@namecomp.ru',      CONVERT(NVARCHAR(256), HASHBYTES('SHA2_256', N'uzWC67'),   2), 0, 0),
    (N'ID 103', 3, N'Федоров Федор Федорович',       N'fedorov@namecomp.ru',     CONVERT(NVARCHAR(256), HASHBYTES('SHA2_256', N'8ntwUp'),   2), 0, 0),
    (N'ID 104', 2, N'Миронов Вениамин Куприянович',  N'mironov@namecomp.ru',     CONVERT(NVARCHAR(256), HASHBYTES('SHA2_256', N'YOyhfR'),   2), 0, 0),
    (N'ID 105', 2, N'Ширяев Ермолай Вениаминович',   N'shiryev@namecomp.ru',     CONVERT(NVARCHAR(256), HASHBYTES('SHA2_256', N'RSbvHv'),   2), 0, 0),
    (N'ID 106', 2, N'Игнатов Кассиан Васильевич',    N'ignatov@namecomp.ru',     CONVERT(NVARCHAR(256), HASHBYTES('SHA2_256', N'rwVDh9'),   2), 0, 0),
    (N'ID 107', 1, N'Хохлов Владимир Мэлсович',      N'hohlov@namecomp.ru',      CONVERT(NVARCHAR(256), HASHBYTES('SHA2_256', N'LdNyos'),   2), 0, 0),
    (N'ID 108', 1, N'Стрелков Мстислав Георгьевич',  N'strelkov@namecomp.ru',    CONVERT(NVARCHAR(256), HASHBYTES('SHA2_256', N'gynQMT'),   2), 0, 0),
    (N'ID 109', 1, N'Беляева Лилия Наумовна',        N'belyeva@namecomp.ru',     CONVERT(NVARCHAR(256), HASHBYTES('SHA2_256', N'AtnDjr'),   2), 0, 0),
    (N'ID 110', 1, N'Смирнова Ульяна Гордеевна',     N'smirnova@namecomp.ru',    CONVERT(NVARCHAR(256), HASHBYTES('SHA2_256', N'JlFRCZ'),   2), 0, 0)
) AS src(EmployeeID, RoleID, FullName, Login, PasswordHash, IsBlocked, FailedAttempts)
ON tgt.EmployeeID = src.EmployeeID
WHEN NOT MATCHED THEN
    INSERT(EmployeeID, RoleID, FullName, Login, PasswordHash, IsBlocked, FailedAttempts)
    VALUES(src.EmployeeID, src.RoleID, src.FullName, src.Login, src.PasswordHash, src.IsBlocked, src.FailedAttempts);
GO

-- -------------------------------------------------------
-- LoginHistory seed (from import file)
-- -------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM LoginHistory)
BEGIN
    INSERT INTO LoginHistory(EmployeeID, Login, LoginTime, LoginResult) VALUES
    (N'ID 101', N'Ivanov@namecomp.ru',   CONVERT(DATETIME,'2022-05-15 13:13:00',120), N'Успешно'),
    (N'ID 102', N'petrov@namecomp.ru',   CONVERT(DATETIME,'2022-05-15 13:13:00',120), N'Успешно'),
    (N'ID 103', N'fedorov@namecomp.ru',  CONVERT(DATETIME,'2022-05-15 13:13:00',120), N'Успешно'),
    (N'ID 104', N'mironov@namecomp.ru',  CONVERT(DATETIME,'2022-05-15 13:13:00',120), N'Успешно'),
    (N'ID 105', N'shiryev@namecomp.ru',  CONVERT(DATETIME,'2022-05-15 13:13:00',120), N'Неуспешно'),
    (N'ID 106', N'ignatov@namecomp.ru',  CONVERT(DATETIME,'2022-05-15 13:13:00',120), N'Успешно'),
    (N'ID 107', N'hohlov@namecomp.ru',   CONVERT(DATETIME,'2022-05-15 13:13:00',120), N'Успешно'),
    (N'ID 108', N'strelkov@namecomp.ru', CONVERT(DATETIME,'2022-05-15 13:13:00',120), N'Неуспешно'),
    (N'ID 109', N'belyeva@namecomp.ru',  CONVERT(DATETIME,'2022-05-15 13:13:00',120), N'Успешно'),
    (N'ID 110', N'smirnova@namecomp.ru', CONVERT(DATETIME,'2022-05-15 13:13:00',120), N'Успешно');
END
GO

-- -------------------------------------------------------
-- Clients (first 10 rows as representative import)
-- -------------------------------------------------------
MERGE Clients AS tgt
USING (VALUES
    (N'45462526', N'Фролов Андрей Иванович',          N'Серия 1180 Номер 176596', '2001-07-14', N'344288, г. Санкт-Петербург, ул. Чехова, 1, кв. 34',              N'gohufreilagrau-3818@yopmail.com',  NULL),
    (N'45462527', N'Николаев Даниил Всеволодович',    N'Серия 2280 Номер 223523', '2001-02-10', N'614164, г. Санкт-Петербург, ул. Степная, 30, кв. 75',            N'xawugosune-1385@yopmail.com',      NULL),
    (N'45462528', N'Снегирев Макар Иванович',         N'Серия 4560 Номер 354155', '1998-05-21', N'394242, г. Санкт-Петербург, ул. Коммунистическая, 43, кв. 57',   N'satrahuddusei-4458@yopmail.com',   NULL),
    (N'45462529', N'Лукьянова Ангелина Борисовна',    N'Серия 1140 Номер 756124', '1992-03-12', N'199234, г. Санкт-Петербург, пр. Просвещения, 15, кв. 12',        N'sample4@yopmail.com',              NULL),
    (N'45462530', N'Сорокин Антон Сергеевич',         N'Серия 3310 Номер 441233', '1985-11-30', N'190000, г. Санкт-Петербург, ул. Садовая, 10, кв. 5',             N'sample5@yopmail.com',              NULL),
    (N'45462531', N'Козлова Мария Дмитриевна',        N'Серия 5540 Номер 112233', '1999-08-17', N'198035, г. Санкт-Петербург, пр. Маршала Жукова, 28, кв. 3',      N'sample6@yopmail.com',              NULL),
    (N'45462532', N'Волков Игорь Павлович',           N'Серия 7760 Номер 998877', '1995-04-05', N'195197, г. Санкт-Петербург, ул. Ириновский пр., 1, кв. 100',     N'sample7@yopmail.com',              NULL),
    (N'45462533', N'Тихонова Светлана Юрьевна',       N'Серия 2250 Номер 334455', '2000-12-25', N'197372, г. Санкт-Петербург, ул. Репищева, 7, кв. 55',            N'sample8@yopmail.com',              NULL),
    (N'45462534', N'Морозов Алексей Николаевич',      N'Серия 6670 Номер 667788', '1988-06-18', N'196066, г. Санкт-Петербург, Московский пр., 212, кв. 8',         N'sample9@yopmail.com',              NULL),
    (N'45462535', N'Захарова Екатерина Олеговна',     N'Серия 9900 Номер 221199', '1993-09-02', N'190068, г. Санкт-Петербург, ул. Декабристов, 46, кв. 14',        N'sample10@yopmail.com',             NULL)
) AS src(ClientCode, FullName, PassportData, BirthDate, Address, Email, Phone)
ON tgt.ClientCode = src.ClientCode
WHEN NOT MATCHED THEN
    INSERT(ClientCode, FullName, PassportData, BirthDate, Address, Email, Phone)
    VALUES(src.ClientCode, src.FullName, src.PassportData, src.BirthDate, src.Address, src.Email, src.Phone);
GO

-- -------------------------------------------------------
-- Services (sample from 696-row import)
-- -------------------------------------------------------
MERGE Services AS tgt
USING (VALUES
    (31,  N'Прокат сноуборда',              N'JUR8R',       1200.00),
    (34,  N'Прокат шлема',                  N'8HDKF34',      200.00),
    (45,  N'Прокат горных лыж (детские)',   N'GLS_KID',      600.00),
    (89,  N'Прокат горнолыжных ботинок',    N'BTK_ALD',      400.00),
    (98,  N'Прокат горнолыжного костюма',   N'KOSTM98',      500.00),
    (99,  N'Прокат горнолыжных перчаток',   N'GLOVE99',      150.00),
    (123, N'Прокат горнолыжных очков',      N'GOGGL123',     250.00),
    (336, N'Прокат лыж',                    N'8HFJHG443',    800.00),
    (353, N'Прокат лыжных палок',           N'87FDJKHJ',     100.00),
    (400, N'Прокат санок',                  N'SANKA400',     300.00),
    (450, N'Прокат тюбинга',                N'TUBE450',      350.00),
    (500, N'Инструктор по сноуборду',       N'INST_SB',     2000.00),
    (501, N'Инструктор по горным лыжам',    N'INST_SK',     2000.00)
) AS src(ServiceID, ServiceName, ServiceCode, PricePerHour)
ON tgt.ServiceID = src.ServiceID
WHEN NOT MATCHED THEN
    INSERT(ServiceID, ServiceName, ServiceCode, PricePerHour)
    VALUES(src.ServiceID, src.ServiceName, src.ServiceCode, src.PricePerHour);
GO

-- -------------------------------------------------------
-- Orders (sample)
-- -------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM Orders)
BEGIN
    INSERT INTO Orders(OrderCode, CreatedDate, CreatedTime, ClientCode, Status, ClosedDate, RentalMinutes, EmployeeID)
    VALUES
    (N'45462526/12.03.2022', '2022-03-12', '09:10:00', N'45462526', N'Новая',    NULL, 120, N'ID 101'),
    (N'45462527/13.03.2022', '2022-03-13', '10:10:00', N'45462527', N'В прокате',NULL, 600, N'ID 102');

    -- Order 1 services: 34, 31, 353, 336
    INSERT INTO OrderServices(OrderID, ServiceID)
    SELECT o.OrderID, s.ServiceID
    FROM Orders o, (VALUES (34),(31),(353),(336)) s(ServiceID)
    WHERE o.OrderCode = N'45462526/12.03.2022';

    -- Order 2 services: 98, 45, 89, 99, 123
    INSERT INTO OrderServices(OrderID, ServiceID)
    SELECT o.OrderID, s.ServiceID
    FROM Orders o, (VALUES (98),(45),(89),(99),(123)) s(ServiceID)
    WHERE o.OrderCode = N'45462527/13.03.2022';
END
GO
