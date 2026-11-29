-- ============================================================
-- MachineHub Seed Script v2 — Run after Schema exists
-- Adds machines for all 5 categories, fixes view
-- ============================================================
USE [MachineHubDB];
GO

-- ============================================================
-- FIX VIEW: vw_BookingSummary (drop & recreate without ImageUrl in Categories)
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
PRINT 'Fixed: dbo.vw_BookingSummary';

-- ============================================================
-- SEED Machines for Earthmoving (CategoryId=2)
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM dbo.Machines WHERE MachineId='JCB-3DX')
BEGIN
    DECLARE @EarthId       INT = (SELECT CategoryId FROM dbo.Categories WHERE CategoryName='Earthmoving');
    DECLARE @AerialId      INT = (SELECT CategoryId FROM dbo.Categories WHERE CategoryName='Aerial Lifts');
    DECLARE @MaterialId    INT = (SELECT CategoryId FROM dbo.Categories WHERE CategoryName='Material Handling');
    DECLARE @GenId         INT = (SELECT CategoryId FROM dbo.Categories WHERE CategoryName='Generators & Power');

    INSERT INTO dbo.Machines
        (MachineId, Brand, ModelName, CategoryId, Weight, Power, Location, DailyRate, DailyRateVal, Status, BadgeClass, ImageUrl, RentUrl, IsAvailable)
    VALUES
    -- ---- Earthmoving (Cat 2) ----
    ('JCB-3DX',  'JCB',         '3DX Backhoe',         @EarthId,   '7,990 kg',  '75 hp',   'Mumbai',    '₹18,000/Day', 18000, 'Available',  'available',   'https://images.unsplash.com/photo-1581094794329-c8112a89af12?auto=format&fit=crop&w=600&q=80', 'SelectDate.aspx?machine=JCB3DX',  1),
    ('CAT-D6',   'Caterpillar', 'D6 Dozer',            @EarthId,   '20,500 kg', '168 hp',  'Pune',      '₹35,000/Day', 35000, 'Available',  'available',   'https://images.unsplash.com/photo-1558618666-fcd25c85cd64?auto=format&fit=crop&w=600&q=80', 'SelectDate.aspx?machine=CATD6',   1),
    ('KOM-WA380','Komatsu',     'WA380 Wheel Loader',  @EarthId,   '19,800 kg', '181 hp',  'Delhi',     '₹28,000/Day', 28000, 'Available',  'available',   'https://images.unsplash.com/photo-1565793979887-5e31f7a7f3fc?auto=format&fit=crop&w=600&q=80', 'SelectDate.aspx?machine=KOMWA380',1),

    -- ---- Aerial Lifts (Cat 3) ----
    ('GEN-S120', 'Genie',       'S-120 Boom Lift',     @AerialId,  '17,977 kg', 'Diesel',  'Mumbai',    '₹18,000/Day', 18000, 'Available',  'available',   'https://images.unsplash.com/photo-1504307651254-35680f356dfd?auto=format&fit=crop&w=600&q=80', 'SelectDate.aspx?machine=GENS120', 1),
    ('JLG-660SJ','JLG',         '660SJ Boom Lift',     @AerialId,  '20,185 kg', 'Diesel',  'Delhi',     '₹22,000/Day', 22000, 'Available',  'available',   'https://images.unsplash.com/photo-1621929747188-0b4dc28498d2?auto=format&fit=crop&w=600&q=80', 'SelectDate.aspx?machine=JLG660SJ',1),
    ('GEN-GS326','Genie',       'GS-3269 Scissor Lift',@AerialId,  '3,355 kg',  'Electric','Pune',      '₹8,000/Day',  8000,  'Available',  'available',   'https://images.unsplash.com/photo-1584463699057-a0e4bde30c72?auto=format&fit=crop&w=600&q=80', 'SelectDate.aspx?machine=GENS326', 1),

    -- ---- Material Handling (Cat 5) ----
    ('TOY-8FGC', 'Toyota',      '8FGCU25 Forklift',    @MaterialId,'4,500 kg',  '80 hp',   'Mumbai',    '₹7,500/Day',  7500,  'Available',  'available',   'https://images.unsplash.com/photo-1586528116311-ad8dd3c8310d?auto=format&fit=crop&w=600&q=80', 'SelectDate.aspx?machine=TOY8FGC', 1),
    ('JCB-533',  'JCB',         '533-105 Telehandler', @MaterialId,'10,100 kg', '109 hp',  'Hyderabad', '₹15,000/Day', 15000, 'Available',  'available',   'https://images.unsplash.com/photo-1565793979887-5e31f7a7f3fc?auto=format&fit=crop&w=600&q=80', 'SelectDate.aspx?machine=JCB533',  1),
    ('CAT-2ET',  'Caterpillar', '2ET Electric Forklift',@MaterialId,'2,100 kg', 'Electric','Chennai',   '₹5,000/Day',  5000,  'Available',  'available',   'https://images.unsplash.com/photo-1558618666-fcd25c85cd64?auto=format&fit=crop&w=600&q=80', 'SelectDate.aspx?machine=CAT2ET',  1),

    -- ---- Generators & Power (Cat 4) ----
    ('CAT-DE500','Caterpillar', 'DE500E 500kVA',       @GenId,     '3,660 kg',  'Diesel',  'Mumbai',    '₹8,000/Day',  8000,  'Available',  'available',   'https://images.unsplash.com/photo-1504307651254-35680f356dfd?auto=format&fit=crop&w=600&q=80', 'SelectDate.aspx?machine=CATDE500',1),
    ('KOH-KD200','Kohler',      'KD200 200kVA',        @GenId,     '2,100 kg',  'Diesel',  'Delhi',     '₹4,500/Day',  4500,  'Available',  'available',   'https://images.unsplash.com/photo-1584463699057-a0e4bde30c72?auto=format&fit=crop&w=600&q=80', 'SelectDate.aspx?machine=KOHKD200',1),
    ('CUM-C500', 'Cummins',     'C500D5 500kVA',       @GenId,     '4,100 kg',  'Diesel',  'Pune',      '₹9,500/Day',  9500,  'Available',  'available',   'https://images.unsplash.com/photo-1621929747188-0b4dc28498d2?auto=format&fit=crop&w=600&q=80', 'SelectDate.aspx?machine=CUMC500', 1);

    -- Update machine counts on categories
    UPDATE dbo.Categories SET MachineCount = (SELECT COUNT(*) FROM dbo.Machines WHERE CategoryId = dbo.Categories.CategoryId);

    PRINT 'Seeded: 12 more machines across all categories';
END
ELSE PRINT 'Extra machines already seeded';

-- ============================================================
-- Update SelectDate.aspx mapping for new machines:
-- Fix the CAT-320 RentUrl to match query string in SelectDate.aspx
-- ============================================================
UPDATE dbo.Machines SET RentUrl='SelectDate.aspx?machine=CAT320'   WHERE MachineId='CAT-320';
UPDATE dbo.Machines SET RentUrl='SelectDate.aspx?machine=PC210LC'   WHERE MachineId='KOM-210';
UPDATE dbo.Machines SET RentUrl='SelectDate.aspx?machine=JCB220X'   WHERE MachineId='JCB-220';
UPDATE dbo.Machines SET RentUrl='SelectDate.aspx?machine=HIT210'    WHERE MachineId='HIT-210';
UPDATE dbo.Machines SET RentUrl='SelectDate.aspx?machine=VOL200'    WHERE MachineId='VOL-200';

-- Fix the VOL-200 and HIT-210 to have # (unavailable) since they are Rented/Maintenance
UPDATE dbo.Machines SET RentUrl='SelectDate.aspx?machine=HIT210',  IsAvailable=0 WHERE MachineId='HIT-210' AND Status='Rented';
UPDATE dbo.Machines SET RentUrl='SelectDate.aspx?machine=VOL200',  IsAvailable=0 WHERE MachineId='VOL-200' AND Status='Maintenance';

PRINT '';
PRINT '=== MachineHub Seed v2 Complete ===';
SELECT 'Categories' AS [Table], COUNT(*) AS [Rows] FROM dbo.Categories
UNION ALL
SELECT 'Machines',   COUNT(*) FROM dbo.Machines
UNION ALL
SELECT 'Users',      COUNT(*) FROM dbo.Users
UNION ALL
SELECT 'Bookings',   COUNT(*) FROM dbo.Bookings;
GO
