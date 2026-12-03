// Page 02: Admin Dashboard — Dashboard.aspx.cs
using System;
using System.Linq;
using System.Web.UI.WebControls;

namespace MachineHub
{
    public partial class Dashboard : AdminPage
    {
        public int EquipmentCount, AvailableCount, CustomerCount, BookingCount;
        public decimal Revenue;
        protected override void OnLoad(EventArgs e) { base.OnLoad(e); BindData(); }
        private void BindData()
        {
            var d = DemoStore.Read();
            EquipmentCount = d.Equipment.Count;
            AvailableCount = d.Equipment.Count(x => DemoStore.Availability(d, x) == "Available" && (d.Categories.FirstOrDefault(c => c.Id == x.CategoryId)?.Active ?? true));
            CustomerCount = d.Customers.Count;
            BookingCount = d.Bookings.Count(x => x.Status == "Pending" || x.Status == "Approved");
            Revenue = d.Bookings.Where(x => x.Paid && x.Status != "Cancelled").Sum(x => x.Amount);
            rptBookings.DataSource = DemoStore.BookingRows(d, d.Bookings.Where(b => (b.Status == "Pending" || b.Status == "Approved") && (Matches(DemoStore.EquipmentName(d, b.EquipmentId)) || Matches(DemoStore.CustomerName(d, b.CustomerId)))).OrderByDescending(b => b.Id));
            rptBookings.DataBind();
            rptActivity.DataSource = d.Activities.Where(a => Matches(a.UserName) || Matches(a.UserEmail) || Matches(a.Details) || Matches(a.ActivityType)).Take(20);
            rptActivity.DataBind();
        }
        protected void Booking_Command(object source, RepeaterCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);
            Save(d =>
            {
                if (e.CommandName == "Approve") DemoStore.Approve(d, id);
                else if (e.CommandName == "Cancel")
                {
                    var b = d.Bookings.Single(x => x.Id == id);
                    if (b.Status != "Pending" && b.Status != "Approved") throw new InvalidOperationException("This booking cannot be cancelled.");
                    if (b.Paid) throw new InvalidOperationException("A paid booking requires a refund before cancellation.");
                    b.Status = "Cancelled";
                }
            }, "Booking updated.");
            BindData();
        }
    }
}
