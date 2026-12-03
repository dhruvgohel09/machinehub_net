// Page 08: Reports and Analytics — Reports.aspx.cs
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.UI.WebControls;

namespace MachineHub
{
    public partial class Reports : AdminPage
    {
        public decimal Revenue;
        public string TopCategory;
        public int ActiveRentals, Utilization, TopShare;
        private DateTime MonthStart => DateTime.ParseExact(ddlMonth.SelectedValue + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture);
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!IsPostBack)
                for (int i = 0; i < 12; i++) { var month = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-i); ddlMonth.Items.Add(new ListItem(month.ToString("MMMM yyyy"), month.ToString("yyyy-MM"))); }
            BindData();
        }
        private IEnumerable<BookingItem> Transactions(HubData d) => d.Bookings.Where(b => b.Paid && b.Status != "Cancelled" && b.PaidOn.HasValue && b.PaidOn.Value >= MonthStart && b.PaidOn.Value < MonthStart.AddMonths(1) && (Matches("TRX-" + b.Id) || Matches(DemoStore.CustomerName(d, b.CustomerId)) || Matches(DemoStore.EquipmentName(d, b.EquipmentId))));
        private void BindData()
        {
            var d = DemoStore.Read(); var transactions = Transactions(d).ToList(); Revenue = transactions.Sum(b => b.Amount);
            var bookings = d.Bookings.Where(b => (b.Status == "Approved" || b.Status == "Completed") && b.StartDate < MonthStart.AddMonths(1) && b.EndDate >= MonthStart).ToList();
            var top = bookings.GroupBy(b => DemoStore.CategoryName(d, d.Equipment.FirstOrDefault(x => x.Id == b.EquipmentId)?.CategoryId ?? 0)).OrderByDescending(g => g.Count()).FirstOrDefault();
            TopCategory = top?.Key ?? "-"; TopShare = (top == null || bookings.Count == 0) ? 0 : (int)Math.Round(100.0 * top.Count() / bookings.Count);
            ActiveRentals = bookings.Count(b => b.Status == "Approved" && b.StartDate <= DateTime.Today && b.EndDate >= DateTime.Today);
            var occupiedDays = new HashSet<string>();
            foreach (var b in bookings)
                for (DateTime day = b.StartDate > MonthStart ? b.StartDate.Date : MonthStart; day <= b.EndDate && day < MonthStart.AddMonths(1); day = day.AddDays(1)) occupiedDays.Add(b.EquipmentId + ":" + day.ToString("yyyy-MM-dd"));
            int capacity = d.Equipment.Count * DateTime.DaysInMonth(MonthStart.Year, MonthStart.Month);
            Utilization = capacity == 0 ? 0 : Math.Min(100, (int)Math.Round(100.0 * occupiedDays.Count / capacity));
            rptTransactions.DataSource = DemoStore.BookingRows(d, transactions.OrderByDescending(b => b.PaidOn)); rptTransactions.DataBind();
            rptActivity.DataSource = d.Activities.Where(a => Matches(a.UserName) || Matches(a.UserEmail) || Matches(a.Details) || Matches(a.ActivityType)); rptActivity.DataBind();
        }
        protected void Month_Changed(object sender, EventArgs e) { BindData(); }
        protected void Export_Click(object sender, EventArgs e)
        {
            var d = DemoStore.Read(); DownloadCsv("report-" + ddlMonth.SelectedValue + ".csv", new[] { "Transaction", "Customer", "Equipment", "Paid Date", "Amount INR" }, Transactions(d).Select(b => new[] { "TRX-" + b.Id, DemoStore.CustomerName(d, b.CustomerId), DemoStore.EquipmentName(d, b.EquipmentId), b.PaidOn.Value.ToString("yyyy-MM-dd"), b.Amount.ToString(CultureInfo.InvariantCulture) }));
        }
    }
}
