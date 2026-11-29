// Persistent local demo storage. All mutations run under one lock.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;

namespace MachineHub
{
    public static class DemoStore
    {
        private static readonly object Gate = new object();
        private static string PathName => HttpContext.Current.Server.MapPath("~/App_Data/MachineHub.json");

        public static HubData Read()
        {
            lock (Gate) { return ReadUnsafe(); }
        }

        public static void Update(Action<HubData> action)
        {
            lock (Gate)
            {
                HubData data = ReadUnsafe();
                action(data);
                WriteUnsafe(data);
            }
        }

        private static HubData ReadUnsafe()
        {
            if (!File.Exists(PathName)) WriteUnsafe(Seed());
            return new JavaScriptSerializer().Deserialize<HubData>(File.ReadAllText(PathName));
        }

        private static void WriteUnsafe(HubData data)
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
            var equipment = d.Equipment.Single(x => x.Id == b.EquipmentId);
            if (equipment.Status != "Available" || !d.Categories.Single(x => x.Id == equipment.CategoryId).Active || !d.Customers.Single(x => x.Id == b.CustomerId).Active)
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
                b.Id, Code = "#BK-" + b.Id, RecordCode = "#RR-" + b.Id,
                Customer = CustomerName(d, b.CustomerId), Initials = Initials(CustomerName(d, b.CustomerId)),
                Company = d.Customers.FirstOrDefault(c => c.Id == b.CustomerId)?.Company,
                Equipment = EquipmentName(d, b.EquipmentId),
                EquipmentCode = d.Equipment.FirstOrDefault(e => e.Id == b.EquipmentId)?.Code,
                Dates = b.StartDate.ToString("dd MMM") + " - " + b.EndDate.ToString("dd MMM"),
                Days = (b.EndDate.Date - b.StartDate.Date).Days + 1,
                Amount = Money(b.Amount), b.Status,
                CanApprove = b.Status == "Pending", CanCancel = b.Status == "Pending" || b.Status == "Approved",
                CanComplete = b.Status == "Approved", CanPay = !b.Paid && (b.Status == "Approved" || b.Status == "Completed"),
                Payment = b.Paid ? "Paid" : "Pending", PaidDate = b.PaidOn?.ToString("MMM dd, yyyy") ?? "-"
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
            string[] categories = { "Earthmoving", "Lifting", "Power Tools", "Compaction", "Material Handling", "Aerial Lifts" };
            for (int i = 0; i < categories.Length; i++) d.Categories.Add(new CategoryItem { Id = i + 1, Name = categories[i], Active = i != 3 });
            d.Equipment.AddRange(new[]
            {
                new EquipmentItem { Id=1, Name="CAT 320 Excavator", Code="EQ-1042", CategoryId=1, Location="Site Alpha - Yard 2", PricePerDay=450 },
                new EquipmentItem { Id=2, Name="Komatsu Forklift 5T", Code="EQ-2291", CategoryId=2, Location="Main Warehouse", PricePerDay=120 },
                new EquipmentItem { Id=3, Name="Honda Generator 10kVA", Code="EQ-5011", CategoryId=3, Location="Service Bay B", PricePerDay=85, Status="Maintenance" },
                new EquipmentItem { Id=4, Name="JCB 3DX Backhoe", Code="EQ-3084", CategoryId=1, Location="Rajkot Yard", PricePerDay=2000 },
                new EquipmentItem { Id=5, Name="JLG 450AJ Boom Lift", Code="EQ-4050", CategoryId=6, Location="Main Warehouse", PricePerDay=8500 },
                new EquipmentItem { Id=6, Name="Bobcat S650 Skid Steer", Code="EQ-6010", CategoryId=1, Location="Rajkot Yard", PricePerDay=12000 }
            });
            d.Customers.AddRange(new[]
            {
                new CustomerItem { Id=1, Name="Amit Patel", Email="amit.patel@example.com", Phone="+91 98765 43210", Company="Patel Infra" },
                new CustomerItem { Id=2, Name="Sneha Gupta", Email="sneha.g@example.com", Phone="+91 87654 32109", Company="Gupta Builders" },
                new CustomerItem { Id=3, Name="Vikram Singh", Email="vikram.singh@example.com", Phone="+91 76543 21098", Company="Singh Contractors", Active=false },
                new CustomerItem { Id=4, Name="Rajesh Kumar", Email="rajesh.k@example.com", Phone="+91 65432 10987", Company="L&T Construction" },
                new CustomerItem { Id=5, Name="John Smith", Email="john@example.com", Phone="+91 90000 11111", Company="Smith Construction" },
                new CustomerItem { Id=6, Name="Alice Johnson", Email="alice@example.com", Phone="+91 90000 22222", Company="Johnson Infra" },
                new CustomerItem { Id=7, Name="Priya Sharma", Email="priya@example.com", Phone="+91 90000 33333", Company="Sharma Enterprises" }
            });
            DateTime month = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            d.Bookings.AddRange(new[]
            {
                new BookingItem { Id=9021, CustomerId=5, EquipmentId=1, StartDate=month.AddDays(11), EndDate=month.AddDays(14), Amount=1800, Status="Pending" },
                new BookingItem { Id=9020, CustomerId=6, EquipmentId=4, StartDate=month.AddDays(13), EndDate=month.AddDays(17), Amount=10000, Status="Approved" },
                new BookingItem { Id=9018, CustomerId=4, EquipmentId=5, StartDate=month.AddDays(-4), EndDate=month.AddDays(3), Amount=68000, Status="Completed", Paid=true, PaidOn=month.AddDays(3) },
                new BookingItem { Id=9015, CustomerId=7, EquipmentId=6, StartDate=month, EndDate=month.AddDays(2), Amount=36000, Status="Cancelled" }
            });
            return d;
        }
    }
}
