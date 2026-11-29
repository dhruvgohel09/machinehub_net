// Page 07: Rental Records — RentalRecords.aspx.cs
using System;
using System.Linq;
using System.Web.UI.WebControls;

namespace MachineHub
{
    public partial class RentalRecords : AdminPage
    {
        public decimal Revenue, PendingPayments;
        public int ActiveRentals, UnpaidCount;
        protected override void OnLoad(EventArgs e) { base.OnLoad(e); BindData(); }
        private System.Collections.Generic.IEnumerable<BookingItem> Filter(HubData d) => d.Bookings.Where(b => (b.Status == "Approved" || b.Status == "Completed") && (ddlPayment.SelectedValue == "" || (b.Paid ? "Paid" : "Pending") == ddlPayment.SelectedValue) && (Matches("#RR-" + b.Id) || Matches(DemoStore.CustomerName(d, b.CustomerId)) || Matches(DemoStore.EquipmentName(d, b.EquipmentId))));
        private void BindData()
        {
            var d = DemoStore.Read(); var all = d.Bookings.Where(b => b.Status == "Approved" || b.Status == "Completed").ToList();
            Revenue = all.Where(b => b.Paid).Sum(b => b.Amount); PendingPayments = all.Where(b => !b.Paid).Sum(b => b.Amount); UnpaidCount = all.Count(b => !b.Paid);
            ActiveRentals = all.Count(b => b.Status == "Approved" && b.StartDate <= DateTime.Today && b.EndDate >= DateTime.Today);
            rptRentals.DataSource = DemoStore.BookingRows(d, Filter(d).OrderByDescending(b => b.Id)); rptRentals.DataBind();
        }
        protected void Filter_Changed(object sender, EventArgs e) { BindData(); }
        protected void Rental_Command(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "Pay") return;
            int id = Convert.ToInt32(e.CommandArgument);
            Save(d => { var b = d.Bookings.Single(x => x.Id == id); if (b.Status != "Approved" && b.Status != "Completed") throw new InvalidOperationException("Only approved or completed rentals can be paid."); if (b.Paid) throw new InvalidOperationException("This rental is already paid."); b.Paid = true; b.PaidOn = DateTime.Today; }, "Payment recorded.");
            BindData();
        }
        protected void Export_Click(object sender, EventArgs e)
        {
            var d = DemoStore.Read(); DownloadCsv("rental-records.csv", new[] { "Record", "Customer", "Equipment", "Start", "End", "Amount INR", "Payment" }, Filter(d).Select(b => new[] { "RR-" + b.Id, DemoStore.CustomerName(d, b.CustomerId), DemoStore.EquipmentName(d, b.EquipmentId), b.StartDate.ToString("yyyy-MM-dd"), b.EndDate.ToString("yyyy-MM-dd"), b.Amount.ToString(System.Globalization.CultureInfo.InvariantCulture), b.Paid ? "Paid" : "Pending" }));
        }
    }
}
