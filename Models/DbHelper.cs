using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;

namespace machinehub
{
    /// <summary>
    /// Central database helper for MachineHub.
    /// Wraps all CRUD operations against MachineHubDB (SQL Server LocalDB / App_Data\MachineHubDB.mdf).
    ///
    /// Tables:
    ///   1. Users          — registered user accounts (with PBKDF2 password hashing)
    ///   2. LoginSessions  — login history / session tracking
    ///   3. Categories     — equipment categories
    ///   4. Machines       — machine/equipment inventory
    ///   5. Bookings       — rental bookings
    ///   6. Payments       — payment / transaction records
    /// </summary>
    public static class DbHelper
    {
        // ----------------------------------------------------------------
        // Connection
        // ----------------------------------------------------------------
        private static string ConnStr =>
            ConfigurationManager.ConnectionStrings["MachineHubDB"].ConnectionString;

        private static SqlConnection OpenConn()
        {
            var conn = new SqlConnection(ConnStr);
            conn.Open();
            return conn;
        }

        // ================================================================
        // PASSWORD HASHING (PBKDF2 — same algorithm as UserStore)
        // ================================================================

        /// <summary>Generates a new random 16-byte salt, returns as base64.</summary>
        public static string GenerateSalt()
        {
            var salt = new byte[16];
            using (var rng = new RNGCryptoServiceProvider())
                rng.GetBytes(salt);
            return Convert.ToBase64String(salt);
        }

        /// <summary>Hashes password with PBKDF2 + provided base64 salt. Returns base64 hash.</summary>
        public static string HashPassword(string password, string base64Salt)
        {
            byte[] salt = Convert.FromBase64String(base64Salt);
            using (var kdf = new Rfc2898DeriveBytes(password, salt, 10000))
                return Convert.ToBase64String(kdf.GetBytes(32));
        }

        /// <summary>
        /// Validates email + password against DB.
        /// Returns user's FullName on success, null on failure.
        /// </summary>
        public static string ValidateLogin(string email, string password)
        {
            const string sql = "SELECT FullName, PasswordHash, PasswordSalt FROM dbo.Users WHERE Email = @Email AND Status = 'Active'";
            var dt = ExecuteQuery(sql, new SqlParameter("@Email", email.ToLower()));
            if (dt.Rows.Count == 0) return null;

            var row    = dt.Rows[0];
            string salt = row["PasswordSalt"].ToString();
            string hash = row["PasswordHash"].ToString();
            if (string.IsNullOrEmpty(salt) || string.IsNullOrEmpty(hash)) return null;

            return HashPassword(password, salt) == hash ? row["FullName"].ToString() : null;
        }

        // ================================================================
        // TABLE 1 — USERS
        // ================================================================

        /// <summary>Returns all users as a DataTable.</summary>
        public static DataTable GetUsers()
        {
            const string sql = @"
                SELECT UserId, FullName, Email, Phone, Role, Status,
                       FORMAT(CreatedDate,'dd MMM yyyy') AS CreatedDate
                FROM   dbo.Users
                ORDER  BY UserId";
            return ExecuteQuery(sql);
        }

        /// <summary>Returns user DataRow for a given email, or null.</summary>
        public static DataRow GetUserByEmail(string email)
        {
            const string sql = "SELECT * FROM dbo.Users WHERE Email = @Email";
            var dt = ExecuteQuery(sql, new SqlParameter("@Email", email.ToLower()));
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        /// <summary>Returns true if an account with that email already exists.</summary>
        public static bool UserExists(string email)
        {
            const string sql = "SELECT COUNT(1) FROM dbo.Users WHERE Email = @Email";
            return (int)ExecuteScalar(sql, new SqlParameter("@Email", email.ToLower())) > 0;
        }

        /// <summary>
        /// Creates a new user with PBKDF2 hashed password.
        /// Returns false if email already registered.
        /// </summary>
        public static bool CreateUser(string email, string name, string phone, string password, string role = "Customer")
        {
            if (UserExists(email)) return false;

            string salt = GenerateSalt();
            string hash = HashPassword(password, salt);

            const string sql = @"
                INSERT INTO dbo.Users (FullName, Email, Phone, PasswordHash, PasswordSalt, Role, Status)
                VALUES (@Name, @Email, @Phone, @Hash, @Salt, @Role, 'Active')";
            ExecuteNonQuery(sql,
                new SqlParameter("@Name",  name),
                new SqlParameter("@Email", email.ToLower()),
                new SqlParameter("@Phone", phone),
                new SqlParameter("@Hash",  hash),
                new SqlParameter("@Salt",  salt),
                new SqlParameter("@Role",  role));
            return true;
        }

        /// <summary>Updates a user's password with a fresh PBKDF2 hash.</summary>
        public static void SetPassword(string email, string newPassword)
        {
            string salt = GenerateSalt();
            string hash = HashPassword(newPassword, salt);

            const string sql = @"
                UPDATE dbo.Users SET PasswordHash = @Hash, PasswordSalt = @Salt
                WHERE  Email = @Email";
            ExecuteNonQuery(sql,
                new SqlParameter("@Hash",  hash),
                new SqlParameter("@Salt",  salt),
                new SqlParameter("@Email", email.ToLower()));
        }

        /// <summary>Updates a user's full name and phone.</summary>
        public static void UpdateUserProfile(string email, string name, string phone)
        {
            const string sql = @"
                UPDATE dbo.Users SET FullName = @Name, Phone = @Phone
                WHERE  Email = @Email";
            ExecuteNonQuery(sql,
                new SqlParameter("@Name",  name),
                new SqlParameter("@Phone", phone),
                new SqlParameter("@Email", email.ToLower()));
        }

        // ================================================================
        // TABLE 2 — LOGIN SESSIONS
        // ================================================================

        /// <summary>Records a new login session entry.</summary>
        public static void LogSession(string sessionId, int userId, string email,
                                      string fullName, string ipAddress = null,
                                      string status = "Success")
        {
            const string sql = @"
                INSERT INTO dbo.LoginSessions (SessionId, UserId, Email, FullName, IpAddress, Status)
                VALUES (@Sid, @Uid, @Email, @Name, @Ip, @Status)";
            ExecuteNonQuery(sql,
                new SqlParameter("@Sid",    sessionId),
                new SqlParameter("@Uid",    userId),
                new SqlParameter("@Email",  email),
                new SqlParameter("@Name",   fullName),
                new SqlParameter("@Ip",     (object)ipAddress ?? DBNull.Value),
                new SqlParameter("@Status", status));
        }

        /// <summary>Returns recent login sessions as a DataTable.</summary>
        public static DataTable GetLoginSessions(int top = 50)
        {
            string sql = $@"
                SELECT TOP {top} SessionId, Email, FullName,
                       FORMAT(LoginTime,'dd MMM yyyy HH:mm') AS LoginTime, Status
                FROM   dbo.LoginSessions
                ORDER  BY LoginTime DESC";
            return ExecuteQuery(sql);
        }

        // ================================================================
        // TABLE 3 — CATEGORIES
        // ================================================================

        /// <summary>Returns all active categories.</summary>
        public static DataTable GetCategories()
        {
            const string sql = @"
                SELECT CategoryId, CategoryName, MachineCount, PriceRange, Description
                FROM   dbo.Categories
                WHERE  IsActive = 1
                ORDER  BY CategoryId";
            return ExecuteQuery(sql);
        }

        // ================================================================
        // TABLE 4 — MACHINES
        // ================================================================

        /// <summary>Returns all machines with their category name.</summary>
        public static DataTable GetMachines(string categoryFilter = null)
        {
            string sql = @"
                SELECT m.MachineId, m.Brand, m.ModelName AS Model, c.CategoryName AS Category,
                       m.Weight, m.Power, m.Location, m.DailyRate, m.DailyRateVal,
                       m.Status, m.BadgeClass, m.ImageUrl, m.RentUrl, m.IsAvailable
                FROM   dbo.Machines m
                INNER  JOIN dbo.Categories c ON m.CategoryId = c.CategoryId";

            if (!string.IsNullOrEmpty(categoryFilter))
                sql += " WHERE c.CategoryName = @Cat ORDER BY m.MachineId";
            else
                sql += " ORDER BY m.MachineId";

            if (!string.IsNullOrEmpty(categoryFilter))
                return ExecuteQuery(sql, new SqlParameter("@Cat", categoryFilter));

            return ExecuteQuery(sql);
        }

        /// <summary>Returns a single machine DataRow by MachineId.</summary>
        public static DataRow GetMachineById(string machineId)
        {
            const string sql = @"
                SELECT m.*, COALESCE(c.CategoryName, 'Heavy Equipment') AS CategoryName
                FROM   dbo.Machines m
                LEFT   JOIN dbo.Categories c ON m.CategoryId = c.CategoryId
                WHERE  m.MachineId = @Id";
            var dt = ExecuteQuery(sql, new SqlParameter("@Id", machineId));
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        // ================================================================
        // TABLE 5 — BOOKINGS
        // ================================================================

        /// <summary>Returns all bookings for a user (by email).</summary>
        public static DataTable GetBookingsByUser(string email)
        {
            const string sql = @"
                SELECT b.BookingId, b.EquipmentName, b.Location, b.Duration,
                       CAST(b.TotalCost AS NVARCHAR) AS TotalCost,
                       b.Status, b.BadgeClass, b.ImageUrl, b.ActionUrl
                FROM   dbo.Bookings b
                INNER  JOIN dbo.Users u ON b.UserId = u.UserId
                WHERE  u.Email = @Email
                ORDER  BY b.BookingDate DESC";
            return ExecuteQuery(sql, new SqlParameter("@Email", email.ToLower()));
        }

        /// <summary>Returns a single booking DataRow by BookingId.</summary>
        public static DataRow GetBookingById(string bookingId)
        {
            const string sql = @"
                SELECT b.*, u.FullName AS CustomerName, u.Email AS CustomerEmail,
                       m.Brand, m.ModelName, c.CategoryName
                FROM   dbo.Bookings b
                INNER  JOIN dbo.Users     u ON b.UserId    = u.UserId
                INNER  JOIN dbo.Machines  m ON b.MachineId = m.MachineId
                INNER  JOIN dbo.Categories c ON m.CategoryId = c.CategoryId
                WHERE  b.BookingId = @Id";
            var dt = ExecuteQuery(sql, new SqlParameter("@Id", bookingId));
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        /// <summary>Creates a new booking record. Returns the generated BookingId.</summary>
        public static string CreateBooking(
            int userId, string machineId, string equipmentName,
            DateTime startDate, DateTime endDate, int durationDays,
            string duration, int rentalFee, int deliveryFee, int taxes, int totalCost,
            string deliveryFullName, string deliveryEmail, string deliveryPhone,
            string deliveryStreet, string deliveryCity, string deliveryState,
            string deliveryPin, string deliveryLandmark, string projectName,
            string location, string imageUrl = null)
        {
            var rnd   = new Random();
            string bkg = "BKG-" + rnd.Next(7000, 9999) + (char)('A' + rnd.Next(0, 3));

            const string sql = @"
                INSERT INTO dbo.Bookings
                    (BookingId, UserId, MachineId, EquipmentName,
                     StartDate, EndDate, DurationDays, Duration,
                     RentalFee, DeliveryFee, Taxes, TotalCost,
                     DeliveryFullName, DeliveryEmail, DeliveryPhone,
                     DeliveryStreet, DeliveryCity, DeliveryState,
                     DeliveryPin, DeliveryLandmark, ProjectName, Location,
                     Status, BadgeClass, ImageUrl, ActionUrl)
                VALUES
                    (@Bkg, @Uid, @Mid, @Equip,
                     @Sd, @Ed, @Days, @Dur,
                     @Rent, @Del, @Tax, @Tot,
                     @DName, @DEmail, @DPhone,
                     @DStreet, @DCity, @DState,
                     @DPin, @DLand, @Proj, @Loc,
                     'Pending', 'pending', @Img, 'BookingDetail.aspx')";

            ExecuteNonQuery(sql,
                new SqlParameter("@Bkg",    bkg),
                new SqlParameter("@Uid",    userId),
                new SqlParameter("@Mid",    machineId),
                new SqlParameter("@Equip",  equipmentName),
                new SqlParameter("@Sd",     startDate),
                new SqlParameter("@Ed",     endDate),
                new SqlParameter("@Days",   durationDays),
                new SqlParameter("@Dur",    duration ?? ""),
                new SqlParameter("@Rent",   rentalFee),
                new SqlParameter("@Del",    deliveryFee),
                new SqlParameter("@Tax",    taxes),
                new SqlParameter("@Tot",    totalCost),
                new SqlParameter("@DName",   deliveryFullName ?? ""),
                new SqlParameter("@DEmail",  deliveryEmail    ?? ""),
                new SqlParameter("@DPhone",  deliveryPhone    ?? ""),
                new SqlParameter("@DStreet", deliveryStreet   ?? ""),
                new SqlParameter("@DCity",   deliveryCity     ?? ""),
                new SqlParameter("@DState",  deliveryState    ?? ""),
                new SqlParameter("@DPin",    deliveryPin      ?? ""),
                new SqlParameter("@DLand",   (object)deliveryLandmark ?? DBNull.Value),
                new SqlParameter("@Proj",    (object)projectName      ?? DBNull.Value),
                new SqlParameter("@Loc",     (object)location         ?? DBNull.Value),
                new SqlParameter("@Img",     (object)imageUrl         ?? DBNull.Value));

            return bkg;
        }

        // ================================================================
        // TABLE 6 — PAYMENTS
        // ================================================================

        /// <summary>Returns all payments as a DataTable.</summary>
        public static DataTable GetPayments()
        {
            const string sql = @"
                SELECT PaymentId, BookingId,
                       CAST(Amount AS NVARCHAR) AS Amount,
                       PaymentMethod,
                       FORMAT(TransactionDate,'dd MMM yyyy') AS TransactionDate,
                       Status
                FROM   dbo.Payments
                ORDER  BY TransactionDate DESC";
            return ExecuteQuery(sql);
        }

        /// <summary>Returns payments for a specific user.</summary>
        public static DataTable GetPaymentsByUser(string email)
        {
            const string sql = @"
                SELECT p.PaymentId, p.BookingId,
                       CAST(p.Amount AS NVARCHAR) AS Amount,
                       p.PaymentMethod,
                       FORMAT(p.TransactionDate,'dd MMM yyyy') AS TransactionDate,
                       p.Status
                FROM   dbo.Payments p
                INNER  JOIN dbo.Users u ON p.UserId = u.UserId
                WHERE  u.Email = @Email
                ORDER  BY p.TransactionDate DESC";
            return ExecuteQuery(sql, new SqlParameter("@Email", email.ToLower()));
        }

        /// <summary>Records a new payment and marks booking as Confirmed. Returns TransactionId.</summary>
        public static string CreatePayment(string bookingId, int userId, int amount,
                                           string paymentMethod, string cardMasked = null,
                                           string nameOnCard = null)
        {
            var rnd = new Random();
            string txn = "TXN-" + DateTime.Now.ToString("yyyyMMdd") + "-" + rnd.Next(1000, 9999);

            const string ins = @"
                INSERT INTO dbo.Payments (PaymentId, BookingId, UserId, Amount, PaymentMethod, CardMasked, NameOnCard, Status)
                VALUES (@Txn, @Bkg, @Uid, @Amt, @Method, @Card, @Name, 'Success')";
            ExecuteNonQuery(ins,
                new SqlParameter("@Txn",    txn),
                new SqlParameter("@Bkg",    bookingId),
                new SqlParameter("@Uid",    userId),
                new SqlParameter("@Amt",    amount),
                new SqlParameter("@Method", paymentMethod),
                new SqlParameter("@Card",   (object)cardMasked ?? DBNull.Value),
                new SqlParameter("@Name",   (object)nameOnCard ?? DBNull.Value));

            // Mark booking as Confirmed
            const string upd = "UPDATE dbo.Bookings SET Status='Confirmed', BadgeClass='confirmed' WHERE BookingId=@Bkg";
            ExecuteNonQuery(upd, new SqlParameter("@Bkg", bookingId));

            return txn;
        }

        // ================================================================
        // VIEW — BookingSummary
        // ================================================================

        /// <summary>Returns the full booking summary view (admin use).</summary>
        public static DataTable GetBookingSummary()
        {
            return ExecuteQuery("SELECT * FROM dbo.vw_BookingSummary ORDER BY BookingDate DESC");
        }

        // ================================================================
        // ADMIN PANEL HELPERS
        // ================================================================

        /// <summary>Ensures a working default Admin account exists in MachineHubDB.</summary>
        public static void EnsureDefaultAdmin()
        {
            try
            {
                const string adminEmail = "admin@machinehub.com";
                DataRow existing = GetUserByEmail(adminEmail);
                if (existing == null)
                {
                    CreateUser(adminEmail, "Admin User", "9999999999", "Admin@123", "Admin");
                }
                else
                {
                    string h = existing["PasswordHash"] == DBNull.Value ? "" : existing["PasswordHash"].ToString();
                    if (string.IsNullOrEmpty(h) || h.Contains("placeholder"))
                    {
                        SetPassword(adminEmail, "Admin@123");
                    }
                    ExecuteNonQuery("UPDATE dbo.Users SET Role='Admin', Status='Active' WHERE Email=@E",
                        new SqlParameter("@E", adminEmail));
                }
            }
            catch { }
        }

        /// <summary>Returns true if the given email belongs to an active Admin user.</summary>
        public static bool IsUserAdmin(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            try
            {
                const string sql = "SELECT COUNT(1) FROM dbo.Users WHERE Email = @Email AND Role = 'Admin' AND Status = 'Active'";
                return (int)ExecuteScalar(sql, new SqlParameter("@Email", email.ToLower())) > 0;
            }
            catch { return false; }
        }

        /// <summary>Returns the Role of a user ('Admin' or 'Customer').</summary>
        public static string GetUserRole(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return "Customer";
            try
            {
                const string sql = "SELECT Role FROM dbo.Users WHERE Email = @Email";
                object res = ExecuteScalar(sql, new SqlParameter("@Email", email.ToLower()));
                return res != null && res != DBNull.Value ? res.ToString() : "Customer";
            }
            catch { return "Customer"; }
        }

        /// <summary>Gets a site setting value from dbo.SiteSettings.</summary>
        public static string GetSetting(string key, string defaultValue = "")
        {
            try
            {
                const string sql = "SELECT SettingValue FROM dbo.SiteSettings WHERE SettingKey = @K";
                object val = ExecuteScalar(sql, new SqlParameter("@K", key));
                return (val != null && val != DBNull.Value) ? val.ToString() : defaultValue;
            }
            catch { return defaultValue; }
        }

        /// <summary>Sets or updates a site setting value in dbo.SiteSettings.</summary>
        public static void SetSetting(string key, string value)
        {
            try
            {
                const string sql = @"
                    IF EXISTS (SELECT 1 FROM dbo.SiteSettings WHERE SettingKey = @K)
                        UPDATE dbo.SiteSettings SET SettingValue = @V WHERE SettingKey = @K
                    ELSE
                        INSERT INTO dbo.SiteSettings (SettingKey, SettingValue) VALUES (@K, @V)";
                ExecuteNonQuery(sql, new SqlParameter("@K", key), new SqlParameter("@V", value));
            }
            catch { }
        }

        /// <summary>Returns summary KPI metrics for the Admin Dashboard.</summary>
        public static DataRow GetDashboardStats()
        {
            const string sql = @"
                SELECT
                    (SELECT COUNT(*) FROM dbo.Machines) AS TotalMachines,
                    (SELECT COUNT(*) FROM dbo.Machines WHERE Status = 'Available') AS AvailableMachines,
                    (SELECT COUNT(*) FROM dbo.Machines WHERE Status IN ('Rented','In-Transit')) AS RentedMachines,
                    (SELECT COUNT(*) FROM dbo.Machines WHERE Status = 'Maintenance') AS MaintenanceMachines,
                    (SELECT COUNT(*) FROM dbo.Bookings) AS TotalBookings,
                    (SELECT COUNT(*) FROM dbo.Bookings WHERE Status = 'Pending') AS PendingBookings,
                    (SELECT COUNT(*) FROM dbo.Bookings WHERE Status IN ('Active','Confirmed')) AS ActiveBookings,
                    (SELECT COUNT(*) FROM dbo.Bookings WHERE Status = 'Completed') AS CompletedBookings,
                    (SELECT COUNT(*) FROM dbo.Users) AS TotalUsers,
                    (SELECT COUNT(*) FROM dbo.Categories WHERE IsActive = 1) AS TotalCategories,
                    ISNULL((SELECT SUM(TotalCost) FROM dbo.Bookings WHERE Status <> 'Cancelled'), 0) AS TotalRevenue";
            DataTable dt = ExecuteQuery(sql);
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        /// <summary>Adds a new machine to inventory and updates category count.</summary>
        public static bool AddMachine(string machineId, int categoryId, string brand, string modelName,
                                      string weight, string power, string location, int dailyRateVal,
                                      string status, string imageUrl)
        {
            const string existsSql = "SELECT COUNT(1) FROM dbo.Machines WHERE MachineId = @Id";
            if ((int)ExecuteScalar(existsSql, new SqlParameter("@Id", machineId)) > 0)
                return false;

            string badge = StatusToBadge(status);
            bool avail   = status.Equals("Available", StringComparison.OrdinalIgnoreCase);
            string rate  = "₹" + dailyRateVal.ToString("N0") + "/Day";
            string rent  = "EquipmentDetail.aspx?machine=" + machineId;

            const string sql = @"
                INSERT INTO dbo.Machines
                    (MachineId, Brand, ModelName, CategoryId, Weight, Power, Location, DailyRate, DailyRateVal, Status, BadgeClass, ImageUrl, RentUrl, IsAvailable)
                VALUES
                    (@Id, @Brand, @Model, @CatId, @Weight, @Power, @Loc, @Rate, @RateVal, @Status, @Badge, @Img, @Rent, @Avail)";
            ExecuteNonQuery(sql,
                new SqlParameter("@Id",      machineId),
                new SqlParameter("@Brand",   brand),
                new SqlParameter("@Model",   modelName),
                new SqlParameter("@CatId",   categoryId),
                new SqlParameter("@Weight",  weight),
                new SqlParameter("@Power",   power),
                new SqlParameter("@Loc",     location),
                new SqlParameter("@Rate",    rate),
                new SqlParameter("@RateVal", dailyRateVal),
                new SqlParameter("@Status",  status),
                new SqlParameter("@Badge",   badge),
                new SqlParameter("@Img",     imageUrl),
                new SqlParameter("@Rent",    rent),
                new SqlParameter("@Avail",   avail));

            RefreshCategoryCounts();
            return true;
        }

        /// <summary>Updates an existing machine record.</summary>
        public static void UpdateMachine(string machineId, int categoryId, string brand, string modelName,
                                         string weight, string power, string location, int dailyRateVal,
                                         string status, string imageUrl)
        {
            string badge = StatusToBadge(status);
            bool avail   = status.Equals("Available", StringComparison.OrdinalIgnoreCase);
            string rate  = "₹" + dailyRateVal.ToString("N0") + "/Day";

            const string sql = @"
                UPDATE dbo.Machines
                SET CategoryId = @CatId, Brand = @Brand, ModelName = @Model,
                    Weight = @Weight, Power = @Power, Location = @Loc,
                    DailyRate = @Rate, DailyRateVal = @RateVal,
                    Status = @Status, BadgeClass = @Badge, ImageUrl = @Img, IsAvailable = @Avail
                WHERE MachineId = @Id";
            ExecuteNonQuery(sql,
                new SqlParameter("@Id",      machineId),
                new SqlParameter("@CatId",   categoryId),
                new SqlParameter("@Brand",   brand),
                new SqlParameter("@Model",   modelName),
                new SqlParameter("@Weight",  weight),
                new SqlParameter("@Power",   power),
                new SqlParameter("@Loc",     location),
                new SqlParameter("@Rate",    rate),
                new SqlParameter("@RateVal", dailyRateVal),
                new SqlParameter("@Status",  status),
                new SqlParameter("@Badge",   badge),
                new SqlParameter("@Img",     imageUrl),
                new SqlParameter("@Avail",   avail));

            RefreshCategoryCounts();
        }

        /// <summary>Updates machine availability status.</summary>
        public static void UpdateMachineStatus(string machineId, string status)
        {
            string badge = StatusToBadge(status);
            bool avail   = status.Equals("Available", StringComparison.OrdinalIgnoreCase);
            const string sql = "UPDATE dbo.Machines SET Status=@S, BadgeClass=@B, IsAvailable=@A WHERE MachineId=@Id";
            ExecuteNonQuery(sql,
                new SqlParameter("@S",  status),
                new SqlParameter("@B",  badge),
                new SqlParameter("@A",  avail),
                new SqlParameter("@Id", machineId));
        }

        /// <summary>Deletes a machine if it has no bookings. Returns false if referenced by bookings.</summary>
        public static bool DeleteMachine(string machineId)
        {
            const string chk = "SELECT COUNT(1) FROM dbo.Bookings WHERE MachineId = @Id";
            if ((int)ExecuteScalar(chk, new SqlParameter("@Id", machineId)) > 0)
                return false;

            ExecuteNonQuery("DELETE FROM dbo.Machines WHERE MachineId = @Id", new SqlParameter("@Id", machineId));
            RefreshCategoryCounts();
            return true;
        }

        private static void RefreshCategoryCounts()
        {
            ExecuteNonQuery("UPDATE dbo.Categories SET MachineCount = (SELECT COUNT(*) FROM dbo.Machines WHERE CategoryId = dbo.Categories.CategoryId)");
        }

        private static string StatusToBadge(string status)
        {
            if (string.IsNullOrEmpty(status)) return "available";
            string s = status.Trim().ToLower();
            if (s == "in-transit" || s == "rented") return s == "rented" ? "rented" : "in-transit";
            if (s == "maintenance") return "maintenance";
            return "available";
        }

        /// <summary>Returns all bookings for Admin management with optional status & search filters.</summary>
        public static DataTable GetAllBookingsAdmin(string statusFilter = null, string search = null)
        {
            string sql = @"
                SELECT b.BookingId, b.MachineId, b.EquipmentName, b.Location,
                       b.StartDate, b.EndDate, b.DurationDays, b.Duration,
                       b.TotalCost, b.Status, b.BadgeClass, b.ImageUrl,
                       FORMAT(b.BookingDate, 'dd MMM yyyy') AS BookingDateText,
                       b.DeliveryFullName, b.DeliveryPhone, b.DeliveryCity,
                       u.FullName AS CustomerName, u.Email AS CustomerEmail
                FROM   dbo.Bookings b
                INNER  JOIN dbo.Users u ON b.UserId = u.UserId
                WHERE  1 = 1";

            var prms = new System.Collections.Generic.List<SqlParameter>();
            if (!string.IsNullOrWhiteSpace(statusFilter) && !statusFilter.Equals("All", StringComparison.OrdinalIgnoreCase))
            {
                sql += " AND b.Status = @Status";
                prms.Add(new SqlParameter("@Status", statusFilter));
            }
            if (!string.IsNullOrWhiteSpace(search))
            {
                sql += " AND (b.BookingId LIKE @Q OR b.EquipmentName LIKE @Q OR u.FullName LIKE @Q OR u.Email LIKE @Q OR b.DeliveryCity LIKE @Q)";
                prms.Add(new SqlParameter("@Q", "%" + search.Trim() + "%"));
            }
            sql += " ORDER BY b.BookingDate DESC";
            return ExecuteQuery(sql, prms.ToArray());
        }

        /// <summary>Updates booking status and matching badge class.</summary>
        public static void UpdateBookingStatus(string bookingId, string status)
        {
            string badge = (status ?? "pending").Trim().ToLower();
            const string sql = "UPDATE dbo.Bookings SET Status = @S, BadgeClass = @B WHERE BookingId = @Id";
            ExecuteNonQuery(sql,
                new SqlParameter("@S",  status),
                new SqlParameter("@B",  badge),
                new SqlParameter("@Id", bookingId));
        }

        /// <summary>Adds a new equipment category.</summary>
        public static void AddCategory(string categoryName, string priceRange, string description)
        {
            const string sql = @"
                INSERT INTO dbo.Categories (CategoryName, MachineCount, PriceRange, Description, IsActive)
                VALUES (@Name, 0, @Range, @Desc, 1)";
            ExecuteNonQuery(sql,
                new SqlParameter("@Name",  categoryName),
                new SqlParameter("@Range", priceRange ?? ""),
                new SqlParameter("@Desc",  description ?? ""));
        }

        /// <summary>Deletes a category if it has no machines. Returns false if machines exist in category.</summary>
        public static bool DeleteCategory(int categoryId)
        {
            if ((int)ExecuteScalar("SELECT COUNT(1) FROM dbo.Machines WHERE CategoryId = @Id", new SqlParameter("@Id", categoryId)) > 0)
                return false;
            ExecuteNonQuery("DELETE FROM dbo.Categories WHERE CategoryId = @Id", new SqlParameter("@Id", categoryId));
            return true;
        }

        /// <summary>Updates user role and status.</summary>
        public static void UpdateUserRoleAndStatus(int userId, string role, string status)
        {
            const string sql = "UPDATE dbo.Users SET Role = @R, Status = @S WHERE UserId = @Id";
            ExecuteNonQuery(sql,
                new SqlParameter("@R",  role),
                new SqlParameter("@S",  status),
                new SqlParameter("@Id", userId));
        }

        // ================================================================
        // ADMIN PANEL <-> CUSTOMER DB LIVE SYNC HELPERS
        // ================================================================

        public static DataTable GetAllCategoriesAdmin()
        {
            return ExecuteQuery("SELECT CategoryId, CategoryName, MachineCount, PriceRange, Description, IsActive FROM dbo.Categories ORDER BY CategoryId");
        }

        public static void UpdateCategoryAdmin(int categoryId, string categoryName, bool isActive)
        {
            const string sql = "UPDATE dbo.Categories SET CategoryName = @Name, IsActive = @Active WHERE CategoryId = @Id";
            ExecuteNonQuery(sql,
                new SqlParameter("@Name", categoryName),
                new SqlParameter("@Active", isActive),
                new SqlParameter("@Id", categoryId));
        }

        public static int AddCategoryAdmin(string categoryName, bool isActive)
        {
            const string sql = @"
                INSERT INTO dbo.Categories (CategoryName, MachineCount, PriceRange, Description, IsActive)
                VALUES (@Name, 0, '', '', @Active);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";
            object res = ExecuteScalar(sql,
                new SqlParameter("@Name", categoryName),
                new SqlParameter("@Active", isActive));
            return res != null && res != DBNull.Value ? Convert.ToInt32(res) : 0;
        }

        public static DataTable GetAllMachinesAdmin()
        {
            const string sql = @"
                SELECT m.MachineId, m.CategoryId, m.Brand, m.ModelName, m.Weight, m.Power,
                       m.Location, m.DailyRate, m.DailyRateVal, m.Status, m.BadgeClass,
                       m.ImageUrl, m.IsAvailable
                FROM   dbo.Machines m
                ORDER  BY m.MachineId";
            return ExecuteQuery(sql);
        }

        public static DataTable GetAllCustomersAdmin()
        {
            const string sql = @"
                SELECT u.UserId, u.FullName, u.Email, u.Phone, u.Role, u.Status, u.CreatedDate,
                       ISNULL((SELECT TOP 1 b.DeliveryCity FROM dbo.Bookings b WHERE b.UserId = u.UserId ORDER BY b.BookingDate DESC), 'Customer') AS Company
                FROM   dbo.Users u
                WHERE  u.Role <> 'Admin'
                ORDER  BY u.UserId";
            return ExecuteQuery(sql);
        }

        public static void UpdateUserAdmin(int userId, string fullName, string email, string phone, string status)
        {
            const string sql = "UPDATE dbo.Users SET FullName = @Name, Email = @Email, Phone = @Phone, Status = @Status WHERE UserId = @Id";
            ExecuteNonQuery(sql,
                new SqlParameter("@Name", fullName),
                new SqlParameter("@Email", email.ToLower()),
                new SqlParameter("@Phone", phone),
                new SqlParameter("@Status", status),
                new SqlParameter("@Id", userId));
        }

        public static void DeleteUserAdmin(int userId)
        {
            ExecuteNonQuery("DELETE FROM dbo.LoginSessions WHERE UserId = @Id", new SqlParameter("@Id", userId));
            ExecuteNonQuery("DELETE FROM dbo.Users WHERE UserId = @Id", new SqlParameter("@Id", userId));
        }

        public static DataTable GetAllBookingsWithPaymentsAdmin()
        {
            const string sql = @"
                SELECT b.BookingId, b.UserId, b.MachineId, b.EquipmentName,
                       b.StartDate, b.EndDate, b.DurationDays, b.TotalCost, b.Status, b.BookingDate,
                       u.FullName AS CustomerName, u.Email AS CustomerEmail,
                       p.PaymentId, p.TransactionDate, p.PaymentMethod, p.Status AS PaymentStatus
                FROM   dbo.Bookings b
                LEFT   JOIN dbo.Users u ON b.UserId = u.UserId
                LEFT   JOIN dbo.Payments p ON b.BookingId = p.BookingId
                ORDER  BY b.BookingDate DESC";
            return ExecuteQuery(sql);
        }

        public static DataTable GetUserActivityAdmin(int top = 50)
        {
            string sql = $@"
                SELECT TOP {top} ActivityType, UserName, UserEmail, Details, Status, ActivityTime
                FROM (
                    SELECT 'Login' AS ActivityType,
                           FullName AS UserName,
                           Email AS UserEmail,
                           'Signed in from ' + ISNULL(IpAddress, 'Web') AS Details,
                           Status,
                           LoginTime AS ActivityTime
                    FROM   dbo.LoginSessions
                    UNION ALL
                    SELECT 'Register' AS ActivityType,
                           FullName AS UserName,
                           Email AS UserEmail,
                           'Registered new ' + Role + ' account' AS Details,
                           Status,
                           CreatedDate AS ActivityTime
                    FROM   dbo.Users
                    WHERE  Role <> 'Admin'
                    UNION ALL
                    SELECT 'Booking' AS ActivityType,
                           ISNULL(u.FullName, b.DeliveryFullName) AS UserName,
                           ISNULL(u.Email, b.DeliveryEmail) AS UserEmail,
                           'Booked ' + b.EquipmentName + ' (' + b.BookingId + ')' AS Details,
                           b.Status,
                           b.BookingDate AS ActivityTime
                    FROM   dbo.Bookings b
                    LEFT   JOIN dbo.Users u ON b.UserId = u.UserId
                    UNION ALL
                    SELECT 'Payment' AS ActivityType,
                           ISNULL(u.FullName, 'Customer') AS UserName,
                           ISNULL(u.Email, '') AS UserEmail,
                           'Paid Rs. ' + CAST(p.Amount AS NVARCHAR) + ' via ' + p.PaymentMethod + ' (' + p.BookingId + ')' AS Details,
                           p.Status,
                           p.TransactionDate AS ActivityTime
                    FROM   dbo.Payments p
                    LEFT   JOIN dbo.Users u ON p.UserId = u.UserId
                ) act
                ORDER BY ActivityTime DESC";
            return ExecuteQuery(sql);
        }

        // ================================================================
        // PRIVATE HELPERS
        // ================================================================

        private static DataTable ExecuteQuery(string sql, params SqlParameter[] prms)
        {
            using (var conn = OpenConn())
            using (var cmd  = new SqlCommand(sql, conn))
            {
                if (prms != null) cmd.Parameters.AddRange(prms);
                var dt = new DataTable();
                using (var da = new SqlDataAdapter(cmd))
                    da.Fill(dt);
                return dt;
            }
        }

        private static void ExecuteNonQuery(string sql, params SqlParameter[] prms)
        {
            using (var conn = OpenConn())
            using (var cmd  = new SqlCommand(sql, conn))
            {
                if (prms != null) cmd.Parameters.AddRange(prms);
                cmd.ExecuteNonQuery();
            }
        }

        private static object ExecuteScalar(string sql, params SqlParameter[] prms)
        {
            using (var conn = OpenConn())
            using (var cmd  = new SqlCommand(sql, conn))
            {
                if (prms != null) cmd.Parameters.AddRange(prms);
                return cmd.ExecuteScalar();
            }
        }
    }
}
