
-- Создаём базу данных, только если её ещё нет (защита от повторного создания)
IF DB_ID(N'TaxiPark') IS NULL
    CREATE DATABASE TaxiPark;
GO

-- Переключаемся на созданную базу
USE TaxiPark;
GO

-- Защита от повторного запуска: если таблица Employees уже есть,
-- скрипт останавливается, чтобы не удалить сохранённые данные
IF OBJECT_ID(N'dbo.Employees', N'U') IS NOT NULL
BEGIN
    PRINT N'Таблицы TaxiPark уже существуют. Повторный запуск остановлен, чтобы не удалить сохранённые данные.';
    RETURN;
END
GO

-- Удаление таблиц (порядок важен: сначала зависимые)
IF OBJECT_ID('dbo.Payments', 'U')        IS NOT NULL DROP TABLE dbo.Payments;
IF OBJECT_ID('dbo.Expenses', 'U')        IS NOT NULL DROP TABLE dbo.Expenses;
IF OBJECT_ID('dbo.RepairRequests', 'U')  IS NOT NULL DROP TABLE dbo.RepairRequests;
IF OBJECT_ID('dbo.VehicleChecks', 'U')   IS NOT NULL DROP TABLE dbo.VehicleChecks;
IF OBJECT_ID('dbo.Shifts', 'U')          IS NOT NULL DROP TABLE dbo.Shifts;
IF OBJECT_ID('dbo.Orders', 'U')          IS NOT NULL DROP TABLE dbo.Orders;
IF OBJECT_ID('dbo.Clients', 'U')         IS NOT NULL DROP TABLE dbo.Clients;
IF OBJECT_ID('dbo.Tariffs', 'U')         IS NOT NULL DROP TABLE dbo.Tariffs;
IF OBJECT_ID('dbo.Cars', 'U')            IS NOT NULL DROP TABLE dbo.Cars;
IF OBJECT_ID('dbo.Employees', 'U')       IS NOT NULL DROP TABLE dbo.Employees;
GO


  -- 1. Сотрудники (администраторы, диспетчеры, водители)
CREATE TABLE dbo.Employees
(
    EmployeeId   INT IDENTITY(1,1) PRIMARY KEY,          -- автоинкрементный ключ
    FullName     NVARCHAR(150) NOT NULL,                 -- ФИО
    Login        NVARCHAR(50)  NOT NULL UNIQUE,          -- логин для входа (уникальный)
    PasswordHash CHAR(64)      NOT NULL,                 -- SHA-256 хеш пароля (64 символа)
    Role         NVARCHAR(20)  NOT NULL
                 CHECK (Role IN (N'Администратор', N'Диспетчер', N'Водитель')),  -- роли ограничены
    Phone        NVARCHAR(30)  NULL,                     -- телефон (может быть NULL)
    IsActive     BIT           NOT NULL CONSTRAINT DF_Employees_IsActive DEFAULT(1), -- активен ли
    CreatedAt    DATETIME2     NOT NULL CONSTRAINT DF_Employees_Created DEFAULT(SYSDATETIME()) -- когда создан
);

  -- 2. Автомобили автопарка
CREATE TABLE dbo.Cars
(
    CarId            INT IDENTITY(1,1) PRIMARY KEY,
    Make             NVARCHAR(60) NOT NULL,              -- марка
    Model            NVARCHAR(60) NOT NULL,              -- модель
    ManufactureYear  INT          NOT NULL,              -- год выпуска
    VIN              NVARCHAR(40) NULL,                  -- VIN-номер
    Plate            NVARCHAR(15) NOT NULL UNIQUE,       -- госномер (уникальный)
    Mileage          INT          NOT NULL DEFAULT(0),   -- пробег
    Status           NVARCHAR(30) NOT NULL DEFAULT(N'Резерв'), -- текущий статус
    InsuranceUntil   DATE         NULL,                  -- страховка действует до
    MaintenanceUntil DATE         NULL,                  -- ТО до
    IsActive         BIT          NOT NULL DEFAULT(1)    -- в эксплуатации / списан
);

   -- 3. Тарифы
CREATE TABLE dbo.Tariffs
(
    TariffId    INT IDENTITY(1,1) PRIMARY KEY,
    Name        NVARCHAR(50)  NOT NULL UNIQUE,           -- название тарифа (уникальное)
    BasePrice   DECIMAL(10,2) NOT NULL,                  -- базовая стоимость посадки
    PricePerKm  DECIMAL(10,2) NOT NULL,                  -- цена за км
    IsActive    BIT           NOT NULL DEFAULT(1)        -- действует ли тариф
);

 --  4. Клиенты
CREATE TABLE dbo.Clients
(
    ClientId  INT IDENTITY(1,1) PRIMARY KEY,
    FullName  NVARCHAR(150) NOT NULL,
    Phone     NVARCHAR(30)  NOT NULL UNIQUE,             -- телефон уникален (идентификатор клиента)
    CreatedAt DATETIME2     NOT NULL DEFAULT(SYSDATETIME())
);

  -- 5. Заказы (центральная таблица — связывает клиента, водителя, машину и тариф)
CREATE TABLE dbo.Orders
(
    OrderId            INT IDENTITY(1001,1) PRIMARY KEY, -- нумерация с 1001
    ClientId           INT NOT NULL REFERENCES dbo.Clients(ClientId),   -- кто заказал
    DriverId           INT NULL     REFERENCES dbo.Employees(EmployeeId), -- кто вёз (может быть не назначен)
    CarId              INT NULL     REFERENCES dbo.Cars(CarId),          -- на какой машине
    TariffId           INT NOT NULL REFERENCES dbo.Tariffs(TariffId),   -- по какому тарифу
    PickupAddress      NVARCHAR(250) NOT NULL,          -- откуда
    DestinationAddress NVARCHAR(250) NOT NULL,          -- куда
    DistanceKm         DECIMAL(8,2)  NOT NULL,          -- расстояние
    TotalCost          DECIMAL(10,2) NOT NULL,          -- итоговая стоимость
    PaymentMethod      NVARCHAR(40)  NOT NULL,          -- способ оплаты
    Status             NVARCHAR(30)  NOT NULL DEFAULT(N'Новый'), -- статус заказа
    CreatedAt          DATETIME2     NOT NULL DEFAULT(SYSDATETIME()), -- когда создан
    CompletedAt        DATETIME2     NULL               -- когда выполнен (NULL пока не выполнен)
);


 --  6. Смены водителей
CREATE TABLE dbo.Shifts
(
    ShiftId   INT IDENTITY(1,1) PRIMARY KEY,
    DriverId  INT NOT NULL REFERENCES dbo.Employees(EmployeeId), -- водитель
    CarId     INT NOT NULL REFERENCES dbo.Cars(CarId),           -- машина
    ShiftDate DATE         NOT NULL,                             -- дата смены
    ShiftType NVARCHAR(40) NOT NULL,                             -- тип (дневная/ночная)
    Status    NVARCHAR(30) NOT NULL DEFAULT(N'Запланирована')   -- статус смены
);

 --  7. Медосмотры и техосмотры перед сменой
CREATE TABLE dbo.VehicleChecks
(
    CheckId         INT IDENTITY(1,1) PRIMARY KEY,
    DriverId        INT  NOT NULL REFERENCES dbo.Employees(EmployeeId),
    CarId           INT  NOT NULL REFERENCES dbo.Cars(CarId),
    MedicalPassed   BIT  NOT NULL DEFAULT(0),            -- прошёл медосмотр
    TechnicalPassed BIT  NOT NULL DEFAULT(0),            -- прошёл техосмотр
    CheckDate       DATE NOT NULL DEFAULT(CAST(GETDATE() AS DATE)),
    UNIQUE (DriverId, CarId, CheckDate)                  -- один осмотр на водителя+машину в день
);

  -- 8. Заявки на ремонт
CREATE TABLE dbo.RepairRequests
(
    RepairId    INT IDENTITY(1,1) PRIMARY KEY,
    DriverId    INT  NOT NULL REFERENCES dbo.Employees(EmployeeId),
    CarId       INT  NOT NULL REFERENCES dbo.Cars(CarId),
    Description NVARCHAR(1000) NOT NULL,                 -- описание неисправности
    Status      NVARCHAR(30)   NOT NULL DEFAULT(N'Новая'),
    CreatedAt   DATETIME2      NOT NULL DEFAULT(SYSDATETIME()),
    ClosedAt    DATETIME2      NULL                      -- когда закрыта
);

 --  9. Платежи по заказам (1 заказ = 1 платёж)

CREATE TABLE dbo.Payments
(
    PaymentId     INT IDENTITY(1,1) PRIMARY KEY,
    OrderId       INT NOT NULL UNIQUE REFERENCES dbo.Orders(OrderId), -- UNIQUE → один платёж на заказ
    Amount        DECIMAL(10,2) NOT NULL,
    PaymentMethod NVARCHAR(40)  NOT NULL,
    PaidAt        DATETIME2     NOT NULL DEFAULT(SYSDATETIME())
);

  -- 10. Расходы таксопарка (топливо, ТО и т.п.)
CREATE TABLE dbo.Expenses
(
    ExpenseId   INT IDENTITY(1,1) PRIMARY KEY,
    Category    NVARCHAR(80)  NOT NULL,                  -- категория расхода
    Description NVARCHAR(250) NULL,
    Amount      DECIMAL(10,2) NOT NULL,
    ExpenseDate DATE          NOT NULL DEFAULT(CAST(GETDATE() AS DATE))
);
-- Индексы для ускорения частых запросов 
CREATE INDEX IX_Orders_Status         ON dbo.Orders(Status);
CREATE INDEX IX_Orders_DriverId       ON dbo.Orders(DriverId);
CREATE INDEX IX_Shifts_DriverDate     ON dbo.Shifts(DriverId, ShiftDate);
CREATE INDEX IX_RepairRequests_Status ON dbo.RepairRequests(Status);
GO

-- Демонстрационные данные
-- Пароли: admin123 / disp123 / driver123 (SHA-256 хеши)

-- Сотрудники (4 шт.: админ, диспетчер, 2 водителя)
INSERT dbo.Employees(FullName, Login, PasswordHash, Role, Phone) VALUES
(N'Администратор системы', N'admin',
 N'240BE518FABD2724DDB6F04EEB1DA5967448D7E831C08C8FA822809F74C720A9', N'Администратор', N'+7 900 000-00-01'),
(N'Елена Смирнова', N'dispatcher',
 N'B806614D83EC9B3AFBEBD51DB50D0D22CDD88A4D5A157598B9A805646BF58F7C', N'Диспетчер', N'+7 900 000-00-02'),
(N'Иван Иванов', N'driver',
 N'494D022492052A06F8F81949639A1D148C1051FA3D4E4688FBD96EFE649CD382', N'Водитель', N'+7 900 000-00-03'),
(N'Пётр Петров', N'driver2',
 N'494D022492052A06F8F81949639A1D148C1051FA3D4E4688FBD96EFE649CD382', N'Водитель', N'+7 900 000-00-04');

-- Автомобили (4 шт.)
INSERT dbo.Cars(Make, Model, ManufactureYear, VIN, Plate, Mileage, Status, InsuranceUntil, MaintenanceUntil) VALUES
(N'Toyota',  N'Camry',   2022, N'JTNB11HK0K3000001', N'А123АА799', 54000,  N'На линии', '2027-08-12', '2027-03-05'),
(N'Kia',     N'Rio',     2021, N'Z94C241BBMR000002', N'В456ВВ799', 82500,  N'Резерв',   '2027-11-18', '2027-01-20'),
(N'Hyundai', N'Solaris', 2023, N'Z94K241CBPR000003', N'С789СС799', 31200,  N'На линии', '2027-06-10', '2027-04-15'),
(N'Skoda',   N'Octavia', 2020, N'TMBJG7NE0L0000004', N'Е321КХ799', 109000, N'Ремонт',   '2027-02-01', '2026-12-10');

-- Тарифы (3 шт.)
INSERT dbo.Tariffs(Name, BasePrice, PricePerKm) VALUES
(N'Эконом',  100, 15),
(N'Комфорт', 180, 20),
(N'Бизнес',  300, 30);

-- Клиенты (3 шт.)
INSERT dbo.Clients(FullName, Phone) VALUES
(N'Алексей Морозов', N'+7 911 111-11-11'),
(N'Мария Волкова',   N'+7 922 222-22-22'),
(N'Дмитрий Соколов', N'+7 933 333-33-33');

-- Осмотры на сегодня (driver 3 → car 1 прошёл всё; driver 4 → car 2 не прошёл медосмотр)
INSERT dbo.VehicleChecks(DriverId, CarId, MedicalPassed, TechnicalPassed, CheckDate) VALUES
(3, 1, 1, 1, CAST(GETDATE() AS DATE)),
(4, 2, 0, 1, CAST(GETDATE() AS DATE));

-- Смены: сегодня и завтра
INSERT dbo.Shifts(DriverId, CarId, ShiftDate, ShiftType, Status) VALUES
(3, 1, CAST(GETDATE() AS DATE),                  N'Дневная', N'Выпущен на линию'),
(4, 2, DATEADD(day, 1, CAST(GETDATE() AS DATE)), N'Дневная', N'Запланирована');

-- Заказы: выполненный, выполняющийся и новый
INSERT dbo.Orders(ClientId, DriverId, CarId, TariffId, PickupAddress, DestinationAddress,
                  DistanceKm, TotalCost, PaymentMethod, Status, CreatedAt, CompletedAt) VALUES
(1, 3, 1, 1, N'ул. Ленина, 10',          N'Аэропорт',          18, 370, N'Наличные',        N'Выполнен',
 DATEADD(day, -2, SYSDATETIME()), DATEADD(day, -2, SYSDATETIME())),
(2, 3, 1, 2, N'Невский проспект, 20',    N'Московский вокзал',  6, 300, N'Банковская карта', N'Выполняется',
 SYSDATETIME(), NULL),
(3, 4, 2, 1, N'ул. Мира, 5',             N'Торговый центр',     8, 220, N'Наличные',        N'Новый',
 SYSDATETIME(), NULL);

-- Платёж только по выполненному заказу (INSERT ... SELECT)
INSERT dbo.Payments(OrderId, Amount, PaymentMethod, PaidAt)
SELECT OrderId, TotalCost, PaymentMethod, CompletedAt
FROM dbo.Orders
WHERE Status = N'Выполнен';

-- Заявка на ремонт
INSERT dbo.RepairRequests(DriverId, CarId, Description, Status) VALUES
(4, 4, N'Посторонний шум в передней подвеске', N'Новая');

-- Расходы за текущий месяц
INSERT dbo.Expenses(Category, Description, Amount, ExpenseDate) VALUES
(N'Топливо',      N'Заправка автопарка', 215000, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1)),
(N'Обслуживание', N'Плановое ТО',         32000, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 2));
GO

PRINT N'База данных TaxiPark создана и заполнена демонстрационными данными.';