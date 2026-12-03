// Live SQL-backed storage for MachineHub Admin, synced with Customer web database (MachineHubDB).
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using machinehub;

namespace MachineHub
{
    public static class DemoStore
    {
        private static readonly object Gate = new object();
        private static string PathName => HttpContext.Current.Server.MapPath("~/App_Data/MachineHub.json");

        public static HubData Read()
        {
            lock (Gate) { return ReadLive(); }
        }

        public static void Update(Action<HubData> action)
        {
            lock (Gate)
            {
                HubData data = ReadLive();

                // Snapshot before mutation so we can sync changes to SQL
                var oldCatIds = data.Categories.ToDictionary(c => c.Id, c => new { c.Name, c.Active });
                var oldEqById = data.Equipment.ToDictionary(e => e.Id, e => new { e.Code, e.Name, e.CategoryId, e.Location, e.PricePerDay, e.Status });
                var oldCustById = data.Customers.ToDictionary(c => c.Id, c => new { c.Name, c.Email, c.Phone, c.Active });
                var oldBkById = data.Bookings.ToDictionary(b => b.Id, b => new { b.DbId, b.Status, b.Paid });

                action(data);

                SyncToDatabase(data, oldCatIds, oldEqById, oldCustById, oldBkById);
                SaveAdminProfileUnsafe(data.Admin);
            }
        }

        private static HubData ReadLive()
        {
            HubData json = ReadJsonUnsafe();
            try
            {
                var d = new HubData { Admin = json.Admin };

                // 1. Categories
                DataTable dtCats = DbHelper.GetAllCategoriesAdmin();
                foreach (DataRow r in dtCats.Rows)
                {
                    d.Categories.Add(new CategoryItem
                    {
                        Id = Convert.ToInt32(r["CategoryId"]),
                        Name = r["CategoryName"].ToString(),
                        Active = r["IsActive"] != DBNull.Value && Convert.ToBoolean(r["IsActive"])
                    });
                }

                // 2. Equipment (Machines)
                DataTable dtMach = DbHelper.GetAllMachinesAdmin();
                var machCodeToIntId = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                int eqIdx = 1;
                foreach (DataRow r in dtMach.Rows)
                {
                    string code = r["MachineId"].ToString();
                    string brand = r["Brand"].ToString();
                    string model = r["ModelName"].ToString();
                    string fullName = string.IsNullOrWhiteSpace(brand) ? model : (brand + " " + model);
                    int id = eqIdx++;
                    machCodeToIntId[code] = id;
                    d.Equipment.Add(new EquipmentItem
                    {
                        Id = id,
                        Code = code,
                        Name = fullName,
                        CategoryId = r["CategoryId"] != DBNull.Value ? Convert.ToInt32(r["CategoryId"]) : 1,
                        Location = r["Location"].ToString(),
                        PricePerDay = r["DailyRateVal"] != DBNull.Value ? Convert.ToDecimal(r["DailyRateVal"]) : 0m,
                        Status = r["Status"].ToString()
                    });
                }

                // 3. Customers (Users)
                DataTable dtUsers = DbHelper.GetAllCustomersAdmin();
                foreach (DataRow r in dtUsers.Rows)
                {
                    d.Customers.Add(new CustomerItem
                    {
                        Id = Convert.ToInt32(r["UserId"]),
                        Name = r["FullName"].ToString(),
                        Email = r["Email"].ToString(),
                        Phone = r["Phone"].ToString(),
                        Company = r["Company"] != DBNull.Value ? r["Company"].ToString() : "Customer",
                        Active = string.Equals(r["Status"].ToString(), "Active", StringComparison.OrdinalIgnoreCase)
                    });
                }

                // 4. Bookings & Payments
                DataTable dtBk = DbHelper.GetAllBookingsWithPaymentsAdmin();
                int bkIdx = 1;
                foreach (DataRow r in dtBk.Rows)
                {
                    string dbId = r["BookingId"].ToString();
                    string machCode = r["MachineId"].ToString();
                    int eqId = machCodeToIntId.ContainsKey(machCode) ? machCodeToIntId[machCode] : 0;
                    string sqlStatus = r["Status"].ToString();
                    string adminStatus = MapFromSqlStatus(sqlStatus);
                    bool hasPayRow = r["PaymentId"] != DBNull.Value && !string.IsNullOrEmpty(r["PaymentId"].ToString());
                    bool isPaid = hasPayRow || sqlStatus.Equals("Confirmed", StringComparison.OrdinalIgnoreCase) || sqlStatus.Equals("Completed", StringComparison.OrdinalIgnoreCase);

                    DateTime? paidOn = null;
                    if (r["TransactionDate"] != DBNull.Value)
                        paidOn = Convert.ToDateTime(r["TransactionDate"]);
                    else if (isPaid && r["BookingDate"] != DBNull.Value)
                        paidOn = Convert.ToDateTime(r["BookingDate"]);

                    d.Bookings.Add(new BookingItem
                    {
                        Id = 9000 + bkIdx++,
                        DbId = dbId,
                        CustomerId = r["UserId"] != DBNull.Value ? Convert.ToInt32(r["UserId"]) : 0,
                        EquipmentId = eqId,
                        StartDate = r["StartDate"] != DBNull.Value ? Convert.ToDateTime(r["StartDate"]) : DateTime.Today,
                        EndDate = r["EndDate"] != DBNull.Value ? Convert.ToDateTime(r["EndDate"]) : DateTime.Today,
                        Amount = r["TotalCost"] != DBNull.Value ? Convert.ToDecimal(r["TotalCost"]) : 0m,
                        Status = adminStatus,
                        Paid = isPaid,
                        PaidOn = paidOn,
                        PaymentMethod = r["PaymentMethod"] != DBNull.Value ? r["PaymentMethod"].ToString() : (isPaid ? "Online" : "")
                    });
                }

                // 5. User Activity (Logins, Registrations, Bookings, Payments)
                DataTable dtAct = DbHelper.GetUserActivityAdmin(50);
                foreach (DataRow r in dtAct.Rows)
                {
                    d.Activities.Add(new UserActivityItem
                    {
                        ActivityType = r["ActivityType"].ToString(),
                        UserName = r["UserName"].ToString(),
                        UserEmail = r["UserEmail"].ToString(),
                        Details = r["Details"].ToString(),
                        Status = r["Status"].ToString(),
                        ActivityTime = r["ActivityTime"] != DBNull.Value ? Convert.ToDateTime(r["ActivityTime"]) : DateTime.Now
                    });
                }

                return d;
            }
            catch
            {
                return json;
            }
        }

        private static void SyncToDatabase<TCat, TEq, TCust, TBk>(
            HubData data,
            Dictionary<int, TCat> oldCats,
            Dictionary<int, TEq> oldEqs,
            Dictionary<int, TCust> oldCusts,
            Dictionary<int, TBk> oldBks)
        {
            // Sync Categories
            var newCatIds = new HashSet<int>(data.Categories.Select(c => c.Id));
            foreach (var c in data.Categories)
            {
                if (!oldCats.ContainsKey(c.Id))
                    DbHelper.AddCategoryAdmin(c.Name, c.Active);
                else
                    DbHelper.UpdateCategoryAdmin(c.Id, c.Name, c.Active);
            }
            foreach (var oldId in oldCats.Keys)
            {
                if (!newCatIds.Contains(oldId))
                    DbHelper.DeleteCategory(oldId);
            }

            // Sync Equipment
            var newEqIds = new HashSet<int>(data.Equipment.Select(e => e.Id));
            foreach (var e in data.Equipment)
            {
                string brand = "";
                string model = e.Name ?? "";
                int sp = model.IndexOf(' ');
                if (sp > 0) { brand = model.Substring(0, sp).Trim(); model = model.Substring(sp + 1).Trim(); }
                else { brand = model; }

                if (!oldEqs.ContainsKey(e.Id))
                {
                    DbHelper.AddMachine(e.Code, e.CategoryId, brand, model, "-", "-", e.Location, (int)e.PricePerDay, e.Status, "Images/excavator.jpg");
                }
                else
                {
                    DataRow existing = DbHelper.GetMachineById(e.Code);
                    string w = existing != null ? existing["Weight"].ToString() : "-";
                    string p = existing != null ? existing["Power"].ToString() : "-";
                    string img = existing != null ? existing["ImageUrl"].ToString() : "Images/excavator.jpg";
                    DbHelper.UpdateMachine(e.Code, e.CategoryId, brand, model, w, p, e.Location, (int)e.PricePerDay, e.Status, img);
                }
            }
            foreach (var kv in oldEqs)
            {
                if (!newEqIds.Contains(kv.Key))
                {
                    dynamic oldEq = kv.Value;
                    DbHelper.DeleteMachine((string)oldEq.Code);
                }
            }

            // Sync Customers
            var newCustIds = new HashSet<int>(data.Customers.Select(c => c.Id));
            foreach (var c in data.Customers)
            {
                string status = c.Active ? "Active" : "Inactive";
                if (!oldCusts.ContainsKey(c.Id))
                {
                    DbHelper.CreateUser(c.Email, c.Name, c.Phone, "Welcome@123", "Customer");
                    if (!c.Active)
                    {
                        DataRow u = DbHelper.GetUserByEmail(c.Email);
                        if (u != null) DbHelper.UpdateUserRoleAndStatus(Convert.ToInt32(u["UserId"]), "Customer", "Inactive");
                    }
                }
                else
                {
                    DbHelper.UpdateUserAdmin(c.Id, c.Name, c.Email, c.Phone, status);
                }
            }
            foreach (var oldId in oldCusts.Keys)
            {
                if (!newCustIds.Contains(oldId))
                    DbHelper.DeleteUserAdmin(oldId);
            }

            // Sync Bookings
            foreach (var b in data.Bookings)
            {
                if (!oldBks.ContainsKey(b.Id))
                {
                    var cust = data.Customers.FirstOrDefault(c => c.Id == b.CustomerId);
                    var eq = data.Equipment.FirstOrDefault(e => e.Id == b.EquipmentId);
                    if (cust != null && eq != null)
                    {
                        int days = Math.Max(1, (b.EndDate.Date - b.StartDate.Date).Days + 1);
                        string datesText = b.StartDate.ToString("MMM dd") + " - " + b.EndDate.ToString("MMM dd, yyyy");
                        string createdId = DbHelper.CreateBooking(
                            cust.Id, eq.Code, eq.Name, b.StartDate, b.EndDate, days,
                            days + " Days", (int)b.Amount, 0, 0, (int)b.Amount,
                            cust.Name, cust.Email, cust.Phone, "-", cust.Company ?? "Site", "Gujarat", "360001", "", "", eq.Location, "Images/excavator.jpg");
                        b.DbId = createdId;
                        if (b.Status != "Pending")
                            DbHelper.UpdateBookingStatus(createdId, MapToSqlStatus(b.Status));
                    }
                }
                else
                {
                    dynamic prev = oldBks[b.Id];
                    string dbId = (string)prev.DbId;
                    if (!string.IsNullOrEmpty(dbId))
                    {
                        if ((string)prev.Status != b.Status)
                            DbHelper.UpdateBookingStatus(dbId, MapToSqlStatus(b.Status));

                        if (!(bool)prev.Paid && b.Paid)
                            DbHelper.CreatePayment(dbId, b.CustomerId, (int)b.Amount, "Admin Recorded");
                    }
                }
            }
        }

        private static string MapFromSqlStatus(string sqlStatus)
        {
            if (string.IsNullOrEmpty(sqlStatus)) return "Pending";
            if (sqlStatus.Equals("Confirmed", StringComparison.OrdinalIgnoreCase) || sqlStatus.Equals("Active", StringComparison.OrdinalIgnoreCase))
                return "Approved";
            if (sqlStatus.Equals("Completed", StringComparison.OrdinalIgnoreCase))
                return "Completed";
            if (sqlStatus.Equals("Cancelled", StringComparison.OrdinalIgnoreCase))
                return "Cancelled";
            return "Pending";
        }

        private static string MapToSqlStatus(string adminStatus)
        {
            if (string.Equals(adminStatus, "Approved", StringComparison.OrdinalIgnoreCase)) return "Confirmed";
            if (string.Equals(adminStatus, "Completed", StringComparison.OrdinalIgnoreCase)) return "Completed";
            if (string.Equals(adminStatus, "Cancelled", StringComparison.OrdinalIgnoreCase)) return "Cancelled";
            return "Pending";
        }

        private static HubData ReadJsonUnsafe()
        {
            if (!File.Exists(PathName)) WriteJsonUnsafe(Seed());
            return new JavaScriptSerializer().Deserialize<HubData>(File.ReadAllText(PathName));
        }

        private static void SaveAdminProfileUnsafe(AdminProfile profile)
        {
            HubData json = ReadJsonUnsafe();
            json.Admin = profile;
            WriteJsonUnsafe(json);
        }

        private static void WriteJsonUnsafe(HubData data)
        {
            Directory.CreateDirectory(System.IO.Path.GetDirectoryName(PathName));
            string temp = PathName + ".tmp";
            File.WriteAllText(temp, new JavaScriptSerializer().Serialize(data), new UTF8Encoding(false));
            if (File.Exists(PathName)) File.Replace(temp, PathName, null);
            else File.Move(temp, PathName);
        }

        public static string HashPassword(string password)
        {
            byte[] salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);
            using (var kdf = new Rfc2898DeriveBytes(password, salt, 100000, HashAlgorithmName.SHA256))
                return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(kdf.GetBytes(32));
        }

        public static bool CheckPassword(string password, string stored)
        {
            if (string.IsNullOrEmpty(stored)) return false;
            string[] parts = stored.Split(':');
            if (parts.Length != 2) return false;
            try
            {
                byte[] expected = Convert.FromBase64String(parts[1]);
                using (var kdf = new Rfc2898DeriveBytes(password, Convert.FromBase64String(parts[0]), 100000, HashAlgorithmName.SHA256))
                {
                    byte[] actual = kdf.GetBytes(32);
                    int different = expected.Length ^ actual.Length;
                    for (int i = 0; i < Math.Min(expected.Length, actual.Length); i++) different |= expected[i] ^ actual[i];
                    return different == 0;
                }
            }
            catch (FormatException) { return false; }
        }

        public static string Money(decimal value) => "Rs. " + value.ToString("N0", CultureInfo.GetCultureInfo("en-IN"));
        public static string CategoryName(HubData d, int id) => d.Categories.FirstOrDefault(x => x.Id == id)?.Name ?? "-";
        public static string CustomerName(HubData d, int id) => d.Customers.FirstOrDefault(x => x.Id == id)?.Name ?? "-";
        public static string EquipmentName(HubData d, int id) => d.Equipment.FirstOrDefault(x => x.Id == id)?.Name ?? "-";
        public static string Initials(string name) => string.Concat((name ?? "").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Take(2).Select(x => x.Substring(0, 1))).ToUpperInvariant();
        public static bool HasConflict(HubData d, BookingItem candidate) => d.Bookings.Any(x => x.Id != candidate.Id && x.EquipmentId == candidate.EquipmentId && x.Status == "Approved" && x.StartDate <= candidate.EndDate && candidate.StartDate <= x.EndDate);

        public static void Approve(HubData d, int id)
        {
            var b = d.Bookings.Single(x => x.Id == id);
            if (b.Status != "Pending") throw new InvalidOperationException("Only a pending booking can be approved.");
            var equipment = d.Equipment.SingleOrDefault(x => x.Id == b.EquipmentId);
            var category = equipment != null ? d.Categories.FirstOrDefault(c => c.Id == equipment.CategoryId) : null;
            var customer = d.Customers.FirstOrDefault(c => c.Id == b.CustomerId);
            if (equipment == null || equipment.Status != "Available" || (category != null && !category.Active) || (customer != null && !customer.Active))
                throw new InvalidOperationException("The equipment, category and customer must be available and active.");
            if (HasConflict(d, b)) throw new InvalidOperationException("These dates overlap an approved booking for this machine.");
            b.Status = "Approved";
        }

        public static string Availability(HubData d, EquipmentItem e)
        {
            if (e.Status != "Available") return e.Status;
            return d.Bookings.Any(b => b.EquipmentId == e.Id && b.Status == "Approved" && b.StartDate.Date <= DateTime.Today && b.EndDate.Date >= DateTime.Today) ? "Rented" : "Available";
        }

        public static IEnumerable<object> BookingRows(HubData d, IEnumerable<BookingItem> source)
        {
            return source.Select(b => new
            {
                b.Id,
                Code = !string.IsNullOrEmpty(b.DbId) ? "#" + b.DbId : "#BK-" + b.Id,
                RecordCode = !string.IsNullOrEmpty(b.DbId) ? "#" + b.DbId : "#RR-" + b.Id,
                Customer = CustomerName(d, b.CustomerId),
                Initials = Initials(CustomerName(d, b.CustomerId)),
                Company = d.Customers.FirstOrDefault(c => c.Id == b.CustomerId)?.Company,
                Equipment = EquipmentName(d, b.EquipmentId),
                EquipmentCode = d.Equipment.FirstOrDefault(e => e.Id == b.EquipmentId)?.Code,
                Dates = b.StartDate.ToString("dd MMM") + " - " + b.EndDate.ToString("dd MMM"),
                Days = Math.Max(1, (b.EndDate.Date - b.StartDate.Date).Days + 1),
                Amount = Money(b.Amount),
                b.Status,
                CanApprove = b.Status == "Pending",
                CanCancel = b.Status == "Pending" || b.Status == "Approved",
                CanComplete = b.Status == "Approved",
                CanPay = !b.Paid && (b.Status == "Approved" || b.Status == "Completed"),
                Payment = b.Paid ? "Paid" : "Pending",
                PaidDate = b.PaidOn?.ToString("MMM dd, yyyy") ?? "-"
            }).Cast<object>();
        }

        public static byte[] Csv(string[] headers, IEnumerable<string[]> rows)
        {
            Func<string, string> cell = value =>
            {
                string s = value ?? "";
                if (s.Length > 0 && "=+-@".IndexOf(s[0]) >= 0) s = "'" + s;
                return "\"" + s.Replace("\"", "\"\"") + "\"";
            };
            var sb = new StringBuilder();
            sb.AppendLine(string.Join(",", headers.Select(cell)));
            foreach (var row in rows) sb.AppendLine(string.Join(",", row.Select(cell)));
            return new UTF8Encoding(true).GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        }

        private static HubData Seed()
        {
            var d = new HubData();
            d.Admin.PasswordHash = HashPassword("Admin@123");
            return d;
        }
    }
}
