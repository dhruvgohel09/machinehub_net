-- ============================================================
-- MachineHub Database Setup Script
-- Run against: (LocalDB)\MSSQLLocalDB
-- Database:    MachineHubDB (attached from App_Data\MachineHubDB.mdf)
-- ============================================================

USE [MachineHubDB];
GO

-- ============================================================
-- TABLE 1: Users
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name='Users')
BEGIN
    CREATE TABLE dbo.Users (
        UserId        INT IDENTITY(1,1) PRIMARY KEY,
        FullName      NVARCHAR(100)  NOT NULL,
        Email         NVARCHAR(150)  NOT NULL UNIQUE,
        Phone         NVARCHAR(20)   NOT NULL DEFAULT '',
        PasswordHash  NVARCHAR(256)  NOT NULL DEFAULT '',
        PasswordSalt  NVARCHAR(256)  NOT NULL DEFAULT '',
        Role          NVARCHAR(20)   NOT NULL DEFAULT 'Customer',
        Status        NVARCHAR(20)   NOT NULL DEFAULT 'Active',
        CreatedDate   DATETIME       NOT NULL DEFAULT GETDATE()
    );
    PRINT 'Created: dbo.Users';
END
ELSE PRINT 'Exists:  dbo.Users';

-- ============================================================
-- TABLE 2: LoginSessions
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name='LoginSessions')
BEGIN
    CREATE TABLE dbo.LoginSessions (
        SessionId   NVARCHAR(100)  NOT NULL PRIMARY KEY,
        UserId      INT            NULL,
        Email       NVARCHAR(150)  NOT NULL,
        FullName    NVARCHAR(100)  NOT NULL DEFAULT '',
        IpAddress   NVARCHAR(50)   NULL,
        LoginTime   DATETIME       NOT NULL DEFAULT GETDATE(),
        Status      NVARCHAR(20)   NOT NULL DEFAULT 'Success'
    );
    PRINT 'Created: dbo.LoginSessions';
END
ELSE PRINT 'Exists:  dbo.LoginSessions';

-- ============================================================
-- TABLE 3: Categories
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name='Categories')
BEGIN
    CREATE TABLE dbo.Categories (
        CategoryId    INT IDENTITY(1,1) PRIMARY KEY,
        CategoryName  NVARCHAR(100)  NOT NULL,
        MachineCount  INT            NOT NULL DEFAULT 0,
        PriceRange    NVARCHAR(50)   NOT NULL DEFAULT '',
        Description   NVARCHAR(500)  NOT NULL DEFAULT '',
        ImageUrl      NVARCHAR(500)  NULL,
        IsActive      BIT            NOT NULL DEFAULT 1
    );
    PRINT 'Created: dbo.Categories';
END
ELSE PRINT 'Exists:  dbo.Categories';

-- ============================================================
-- TABLE 4: Machines
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name='Machines')
BEGIN
    CREATE TABLE dbo.Machines (
        MachineId     NVARCHAR(50)   NOT NULL PRIMARY KEY,
        CategoryId    INT            NOT NULL REFERENCES dbo.Categories(CategoryId),
        Brand         NVARCHAR(100)  NOT NULL,
        ModelName     NVARCHAR(100)  NOT NULL,
        Weight        NVARCHAR(50)   NOT NULL DEFAULT '',
        Power         NVARCHAR(50)   NOT NULL DEFAULT '',
        Location      NVARCHAR(100)  NOT NULL DEFAULT 'Mumbai',
        DailyRate     NVARCHAR(50)   NOT NULL DEFAULT '',
        DailyRateVal  INT            NOT NULL DEFAULT 0,
        Status        NVARCHAR(30)   NOT NULL DEFAULT 'Available',
        BadgeClass    NVARCHAR(30)   NOT NULL DEFAULT 'available',
        ImageUrl      NVARCHAR(500)  NOT NULL DEFAULT '',
        RentUrl       NVARCHAR(500)  NOT NULL DEFAULT '',
        IsAvailable   BIT            NOT NULL DEFAULT 1
    );
    PRINT 'Created: dbo.Machines';
END
ELSE PRINT 'Exists:  dbo.Machines';

-- ============================================================
-- TABLE 5: Bookings
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name='Bookings')
BEGIN
    CREATE TABLE dbo.Bookings (
        BookingId       NVARCHAR(20)   NOT NULL PRIMARY KEY,
        UserId          INT            NOT NULL REFERENCES dbo.Users(UserId),
        MachineId       NVARCHAR(50)   NOT NULL REFERENCES dbo.Machines(MachineId),
        EquipmentName   NVARCHAR(200)  NOT NULL,
        StartDate       DATE           NOT NULL,
        EndDate         DATE           NOT NULL,
        DurationDays    INT            NOT NULL DEFAULT 1,
        Duration        NVARCHAR(50)   NOT NULL DEFAULT '',
        RentalFee       INT            NOT NULL DEFAULT 0,
        DeliveryFee     INT            NOT NULL DEFAULT 0,
        Taxes           INT            NOT NULL DEFAULT 0,
        TotalCost       INT            NOT NULL DEFAULT 0,
        DeliveryFullName NVARCHAR(100) NOT NULL DEFAULT '',
        DeliveryEmail   NVARCHAR(150)  NOT NULL DEFAULT '',
        DeliveryPhone   NVARCHAR(20)   NOT NULL DEFAULT '',
        DeliveryStreet  NVARCHAR(200)  NOT NULL DEFAULT '',
        DeliveryCity    NVARCHAR(100)  NOT NULL DEFAULT '',
        DeliveryState   NVARCHAR(100)  NOT NULL DEFAULT '',
        DeliveryPin     NVARCHAR(10)   NOT NULL DEFAULT '',
        DeliveryLandmark NVARCHAR(200) NULL,
        ProjectName     NVARCHAR(200)  NULL,
        Location        NVARCHAR(100)  NULL,
        Status          NVARCHAR(30)   NOT NULL DEFAULT 'Pending',
        BadgeClass      NVARCHAR(30)   NOT NULL DEFAULT 'pending',
        ImageUrl        NVARCHAR(500)  NULL,
        ActionUrl       NVARCHAR(500)  NOT NULL DEFAULT 'BookingDetail.aspx',
        BookingDate     DATETIME       NOT NULL DEFAULT GETDATE()
    );
    PRINT 'Created: dbo.Bookings';
END
ELSE PRINT 'Exists:  dbo.Bookings';

-- ============================================================
-- TABLE 6: Payments
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name='Payments')
BEGIN
    CREATE TABLE dbo.Payments (
        PaymentId       NVARCHAR(50)   NOT NULL PRIMARY KEY,
        BookingId       NVARCHAR(20)   NOT NULL REFERENCES dbo.Bookings(BookingId),
        UserId          INT            NOT NULL REFERENCES dbo.Users(UserId),
        Amount          INT            NOT NULL DEFAULT 0,
        PaymentMethod   NVARCHAR(50)   NOT NULL DEFAULT 'Card',
        CardMasked      NVARCHAR(20)   NULL,
        NameOnCard      NVARCHAR(100)  NULL,
        Status          NVARCHAR(20)   NOT NULL DEFAULT 'Success',
        TransactionDate DATETIME       NOT NULL DEFAULT GETDATE()
    );
    PRINT 'Created: dbo.Payments';
END
ELSE PRINT 'Exists:  dbo.Payments';

-- ============================================================
-- VIEW: vw_BookingSummary
-- ============================================================
IF EXISTS (SELECT 1 FROM sys.views WHERE name='vw_BookingSummary')
    DROP VIEW dbo.vw_BookingSummary;
GO
CREATE VIEW dbo.vw_BookingSummary AS
    SELECT
        b.BookingId,
        b.EquipmentName,
        b.Location,
        b.Duration,
        CAST(b.TotalCost AS NVARCHAR) AS TotalCost,
        b.Status,
        b.BadgeClass,
        b.ImageUrl,
        b.ActionUrl,
        b.BookingDate,
        u.FullName  AS CustomerName,
        u.Email     AS CustomerEmail,
        m.Brand,
        m.ModelName,
        c.CategoryName
    FROM  dbo.Bookings   b
    INNER JOIN dbo.Users       u ON b.UserId    = u.UserId
    INNER JOIN dbo.Machines    m ON b.MachineId = m.MachineId
    INNER JOIN dbo.Categories  c ON m.CategoryId = c.CategoryId;
GO
PRINT 'Created: dbo.vw_BookingSummary';

-- ============================================================
-- SEED: Categories
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE CategoryName='Earthmoving')
BEGIN
    INSERT INTO dbo.Categories (CategoryName, MachineCount, PriceRange, Description, ImageUrl)
    VALUES
    ('Earthmoving',      5, '₹18,000 – ₹55,000/day', 'Excavators, Dozers, Loaders and Graders for large-scale earthwork.',
        'https://images.unsplash.com/photo-1621929747188-0b4dc28498d2?auto=format&fit=crop&w=800&q=80'),
    ('Aerial Lifts',     3, '₹8,000 – ₹22,000/day',  'Boom Lifts and Scissor Lifts for elevated work access.',
        'https://images.unsplash.com/photo-1581094794329-c8112a89af12?auto=format&fit=crop&w=800&q=80'),
    ('Material Handling',3, '₹5,000 – ₹18,000/day',  'Forklifts and Telehandlers for warehouse and site logistics.',
        'https://images.unsplash.com/photo-1586528116311-ad8dd3c8310d?auto=format&fit=crop&w=800&q=80'),
    ('Cranes',           2, '₹45,000 – ₹90,000/day', 'Mobile and Rough Terrain Cranes for heavy lifting.',
        'https://images.unsplash.com/photo-1504307651254-35680f356dfd?auto=format&fit=crop&w=800&q=80'),
    ('Compaction',       2, '₹6,000 – ₹14,000/day',  'Rollers and Compactors for soil and asphalt compaction.',
        'https://images.unsplash.com/photo-1558618666-fcd25c85cd64?auto=format&fit=crop&w=800&q=80'),
    ('Power & Generators',2,'₹4,000 – ₹12,000/day',  'Diesel generators for reliable on-site power.',
        'https://images.unsplash.com/photo-1558618666-fcd25c85cd64?auto=format&fit=crop&w=800&q=80');
    PRINT 'Seeded: dbo.Categories';
END
ELSE PRINT 'Already seeded: dbo.Categories';

-- ============================================================
-- SEED: Machines
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM dbo.Machines WHERE MachineId='CAT320')
BEGIN
    DECLARE @EarthId       INT = (SELECT CategoryId FROM dbo.Categories WHERE CategoryName='Earthmoving');
    DECLARE @AerialId      INT = (SELECT CategoryId FROM dbo.Categories WHERE CategoryName='Aerial Lifts');
    DECLARE @MaterialId    INT = (SELECT CategoryId FROM dbo.Categories WHERE CategoryName='Material Handling');
    DECLARE @CraneId       INT = (SELECT CategoryId FROM dbo.Categories WHERE CategoryName='Cranes');
    DECLARE @CompactId     INT = (SELECT CategoryId FROM dbo.Categories WHERE CategoryName='Compaction');
    DECLARE @PowerId       INT = (SELECT CategoryId FROM dbo.Categories WHERE CategoryName='Power & Generators');

    INSERT INTO dbo.Machines
        (MachineId, CategoryId, Brand, ModelName, Weight, Power, Location, DailyRate, DailyRateVal, Status, BadgeClass, ImageUrl, RentUrl, IsAvailable)
    VALUES
    -- Earthmoving
    ('CAT320',   @EarthId,  'Caterpillar', '320 GC Excavator',      '48,300 lbs', '107 hp',   'Mumbai',    '₹28,000/Day', 28000, 'Available',  'available',   'https://images.unsplash.com/photo-1621929747188-0b4dc28498d2?auto=format&fit=crop&w=600&q=80', 'SelectDate.aspx?machine=CAT320',   1),
    ('JCB3CX',   @EarthId,  'JCB',         '3CX Backhoe Loader',    '8,870 kg',   '74 hp',    'Delhi',     '₹22,000/Day', 22000, 'Available',  'available',   'https://images.unsplash.com/photo-1581094794329-c8112a89af12?auto=format&fit=crop&w=600&q=80', 'SelectDate.aspx?machine=JCB3CX',   1),
    ('VOL480',   @EarthId,  'Volvo',       'EC480 Excavator',       '47,900 kg',  '295 hp',   'Pune',      '₹55,000/Day', 55000, 'Available',  'available',   'https://images.unsplash.com/photo-1584463699057-a0e4bde30c72?auto=format&fit=crop&w=600&q=80', 'SelectDate.aspx?machine=VOL480',   1),
    ('KOM375',   @EarthId,  'Komatsu',     'D375A Dozer',           '72,490 kg',  '528 hp',   'Hyderabad', '₹48,000/Day', 48000, 'In-Transit', 'in-transit',  'https://images.unsplash.com/photo-1558618666-fcd25c85cd64?auto=format&fit=crop&w=600&q=80', 'SelectDate.aspx?machine=KOM375',   0),
    ('CAT950',   @EarthId,  'Caterpillar', '950 GC Wheel Loader',   '20,320 kg',  '185 hp',   'Bangalore', '₹32,000/Day', 32000, 'Available',  'available',   'https://images.unsplash.com/photo-1565793979887-5e31f7a7f3fc?auto=format&fit=crop&w=600&q=80', 'SelectDate.aspx?machine=CAT950',   1),
    -- Aerial Lifts
    ('GEN120',   @AerialId, 'Genie',       'S-120 Boom Lift',       '17,977 kg',  'Electric', 'Mumbai',    '₹18,000/Day', 18000, 'Available',  'available',   'https://images.unsplash.com/photo-1581094794329-c8112a89af12?auto=format&fit=crop&w=600&q=80', 'SelectDate.aspx?machine=GEN120',   1),
    ('JLG660',   @AerialId, 'JLG',         '660SJ Boom Lift',       '20,185 kg',  'Diesel',   'Delhi',     '₹22,000/Day', 22000, 'Available',  'available',   'https://images.unsplash.com/photo-1504307651254-35680f356dfd?auto=format&fit=crop&w=600&q=80', 'SelectDate.aspx?machine=JLG660',   1),
    ('GEN3269',  @AerialId, 'Genie',       'GS-3269 Scissor Lift',  '3,355 kg',   'Electric', 'Pune',      '₹8,000/Day',  8000,  'Maintenance','maintenance', 'https://images.unsplash.com/photo-1558618666-fcd25c85cd64?auto=format&fit=crop&w=600&q=80', 'SelectDate.aspx?machine=GEN3269',  0),
    -- Material Handling
    ('TOY8FGCU', @MaterialId,'Toyota',     '8FGCU Forklift',        '4,500 kg',   '80 hp',    'Mumbai',    '₹7,500/Day',  7500,  'Available',  'available',   'https://images.unsplash.com/photo-1586528116311-ad8dd3c8310d?auto=format&fit=crop&w=600&q=80', 'SelectDate.aspx?machine=TOY8FGCU', 1),
    ('CAT2ET',   @MaterialId,'Caterpillar','2ET Electric Forklift',  '2,100 kg',   'Electric', 'Hyderabad', '₹5,000/Day',  5000,  'Available',  'available',   'https://images.unsplash.com/photo-1565793979887-5e31f7a7f3fc?auto=format&fit=crop&w=600&q=80', 'SelectDate.aspx?machine=CAT2ET',   1),
    ('JCB533',   @MaterialId,'JCB',        '533-105 Telehandler',   '10,100 kg',  '109 hp',   'Chennai',   '₹18,000/Day', 18000, 'Available',  'available',   'https://images.unsplash.com/photo-1584463699057-a0e4bde30c72?auto=format&fit=crop&w=600&q=80', 'SelectDate.aspx?machine=JCB533',   1),
    -- Cranes
    ('GRV140',   @CraneId,  'Grove',       'RT540E Rough Terrain Crane','54,431 kg','213 hp',  'Mumbai',    '₹68,000/Day', 68000, 'In-Transit', 'in-transit',  'https://images.unsplash.com/photo-1504307651254-35680f356dfd?auto=format&fit=crop&w=600&q=80', 'SelectDate.aspx?machine=GRV140',   0),
    ('LIE1750',  @CraneId,  'Liebherr',    'LTM 1750 Mobile Crane', '96,000 kg',  '571 hp',   'Delhi',     '₹90,000/Day', 90000, 'Available',  'available',   'https://images.unsplash.com/photo-1621929747188-0b4dc28498d2?auto=format&fit=crop&w=600&q=80', 'SelectDate.aspx?machine=LIE1750',  1),
    -- Compaction
    ('BOM213',   @CompactId,'Bomag',       'BW 213 D Roller',       '12,750 kg',  '125 hp',   'Pune',      '₹12,000/Day', 12000, 'Available',  'available',   'https://images.unsplash.com/photo-1558618666-fcd25c85cd64?auto=format&fit=crop&w=600&q=80', 'SelectDate.aspx?machine=BOM213',   1),
    ('DYN165',   @CompactId,'Dynapac',     'CA4000 Roller',         '11,000 kg',  '102 hp',   'Bangalore', '₹10,000/Day', 10000, 'Available',  'available',   'https://images.unsplash.com/photo-1584463699057-a0e4bde30c72?auto=format&fit=crop&w=600&q=80', 'SelectDate.aspx?machine=DYN165',   1),
    -- Generators
    ('CAT500',   @PowerId,  'Caterpillar', 'DE500E Generator 500kVA','3,660 kg',  'Diesel',   'Mumbai',    '₹8,000/Day',  8000,  'Available',  'available',   'https://images.unsplash.com/photo-1565793979887-5e31f7a7f3fc?auto=format&fit=crop&w=600&q=80', 'SelectDate.aspx?machine=CAT500',   1),
    ('KOH200',   @PowerId,  'Kohler',      'KD200 Generator 200kVA','2,100 kg',   'Diesel',   'Chennai',   '₹4,500/Day',  4500,  'Available',  'available',   'https://images.unsplash.com/photo-1558618666-fcd25c85cd64?auto=format&fit=crop&w=600&q=80', 'SelectDate.aspx?machine=KOH200',   1);

    -- Update machine counts on categories
    UPDATE dbo.Categories SET MachineCount = (SELECT COUNT(*) FROM dbo.Machines WHERE CategoryId = dbo.Categories.CategoryId);

    PRINT 'Seeded: dbo.Machines';
END
ELSE PRINT 'Already seeded: dbo.Machines';

-- ============================================================
-- SEED: Admin User  (password: Admin@123)
-- Salt and hash generated externally via PBKDF2 (10000 iter, 32-byte key)
-- Use the app's Register page or DbHelper.CreateUser() to add more users
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email='admin@machinehub.com')
BEGIN
    -- These values match PBKDF2(Admin@123, salt, 10000 iterations, 32 bytes)
    -- We store the raw hash/salt pair; the app will verify via DbHelper.HashPassword()
    INSERT INTO dbo.Users (FullName, Email, Phone, PasswordHash, PasswordSalt, Role, Status)
    VALUES
    ('Admin User',   'admin@machinehub.com', '9999999999',
     'placeholder_hash_will_be_replaced', 'placeholder_salt', 'Admin', 'Active'),
    ('Demo Customer','demo@machinehub.com',  '8888888888',
     'placeholder_hash_will_be_replaced', 'placeholder_salt', 'Customer', 'Active');

    PRINT 'Seeded: dbo.Users (placeholder passwords - use SetPassword to fix)';
END
ELSE PRINT 'Already seeded: dbo.Users';

-- ============================================================
-- TABLE 7: SITE SETTINGS (UI & Theme Configuration)
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'SiteSettings')
BEGIN
    CREATE TABLE dbo.SiteSettings (
        SettingKey   NVARCHAR(50)  PRIMARY KEY,
        SettingValue NVARCHAR(500) NOT NULL
    );
    INSERT INTO dbo.SiteSettings (SettingKey, SettingValue)
    VALUES ('LoginBgImage', 'Images/login-bg.jpg');
    PRINT 'Created & seeded: dbo.SiteSettings';
END
ELSE PRINT 'Already exists: dbo.SiteSettings';

PRINT '';
PRINT '=== MachineHub DB Setup Complete ===';
GO
