// Page 06: Bookings — Bookings.aspx.cs
using System;
using System.Globalization;
using System.Linq;
using System.Web.UI.WebControls;

namespace MachineHub
{
    public partial class Bookings : AdminPage
    {
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!IsPostBack)
            {
                var d = DemoStore.Read();
                ddlCustomer.DataSource = d.Customers.Where(x => x.Active); ddlCustomer.DataTextField = "Name"; ddlCustomer.DataValueField = "Id"; ddlCustomer.DataBind();
                ddlEquipment.DataSource = d.Equipment.Where(x => x.Status == "Available" && d.Categories.Single(c => c.Id == x.CategoryId).Active); ddlEquipment.DataTextField = "Name"; ddlEquipment.DataValueField = "Id"; ddlEquipment.DataBind();
                int id; if (int.TryParse(Request.QueryString["id"], out id)) ShowDetails(id);
            }
            BindData();
        }
        private void BindData()
        {
            var d = DemoStore.Read(); var source = d.Bookings.Where(b => (ddlStatus.SelectedValue == "" || b.Status == ddlStatus.SelectedValue) && (Matches("#BK-" + b.Id) || Matches(DemoStore.CustomerName(d, b.CustomerId)) || Matches(DemoStore.EquipmentName(d, b.EquipmentId))));
            DateTime from, to;
            if (DateTime.TryParseExact(txtFrom.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out from)) source = source.Where(b => b.EndDate >= from);
            if (DateTime.TryParseExact(txtTo.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out to)) source = source.Where(b => b.StartDate <= to);
            if (!string.IsNullOrEmpty(txtFrom.Text) && !string.IsNullOrEmpty(txtTo.Text) && txtFrom.Text.CompareTo(txtTo.Text) > 0) { Notice("End date must be on or after start date."); source = source.Take(0); }
            rptBookings.DataSource = DemoStore.BookingRows(d, source.OrderByDescending(b => b.Id)); rptBookings.DataBind();
        }
        protected void Add_Click(object sender, EventArgs e) { pnlEditor.Visible = true; txtStart.Text = txtEnd.Text = DateTime.Today.ToString("yyyy-MM-dd"); }
        protected void CancelEditor_Click(object sender, EventArgs e) { pnlEditor.Visible = false; }
        protected void Close_Click(object sender, EventArgs e) { pnlDetails.Visible = false; }
        protected void Filter_Changed(object sender, EventArgs e) { BindData(); }
        protected void Save_Click(object sender, EventArgs e)
        {
            if (Save(d =>
            {
                DateTime start, end; int customerId, equipmentId;
                if (!int.TryParse(ddlCustomer.SelectedValue, out customerId) || !int.TryParse(ddlEquipment.SelectedValue, out equipmentId)) throw new InvalidOperationException("Add an active customer and available equipment before booking.");
                if (!DateTime.TryParseExact(txtStart.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out start) || !DateTime.TryParseExact(txtEnd.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out end) || end < start || (end - start).TotalDays > 365) throw new InvalidOperationException("Choose valid dates within a one-year rental period.");
                var equipment = d.Equipment.Single(x => x.Id == equipmentId);
                if (equipment.Status != "Available" || !d.Categories.Single(c => c.Id == equipment.CategoryId).Active || !d.Customers.Single(x => x.Id == customerId).Active) throw new InvalidOperationException("Choose available equipment and an active customer.");
                var b = new BookingItem { Id = d.Bookings.Select(x => x.Id).DefaultIfEmpty(9000).Max() + 1, CustomerId = customerId, EquipmentId = equipmentId, StartDate = start, EndDate = end, Amount = equipment.PricePerDay * ((end - start).Days + 1) };
                if (DemoStore.HasConflict(d, b)) throw new InvalidOperationException("The equipment is already booked for these dates.");
                d.Bookings.Add(b);
            }, "Booking request created.")) pnlEditor.Visible = false;
            BindData();
        }
        private void ShowDetails(int id)
        {
            var d = DemoStore.Read(); var b = d.Bookings.FirstOrDefault(x => x.Id == id);
            if (b == null) { Notice("Booking not found."); return; }
            litDetails.Text = "<dl class=\"details\"><dt>Booking</dt><dd>#BK-" + id + "</dd><dt>Customer</dt><dd>" + E(DemoStore.CustomerName(d, b.CustomerId)) + "</dd><dt>Equipment</dt><dd>" + E(DemoStore.EquipmentName(d, b.EquipmentId)) + "</dd><dt>Dates</dt><dd>" + b.StartDate.ToString("dd MMM yyyy") + " - " + b.EndDate.ToString("dd MMM yyyy") + "</dd><dt>Amount</dt><dd>" + Money(b.Amount) + "</dd><dt>Status</dt><dd>" + E(b.Status) + "</dd><dt>Payment</dt><dd>" + (b.Paid ? "Paid" : "Pending") + "</dd></dl>";
            pnlDetails.Visible = true;
        }
        protected void Booking_Command(object source, RepeaterCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "View") { ShowDetails(id); return; }
            Save(d =>
            {
                var b = d.Bookings.Single(x => x.Id == id);
                if (e.CommandName == "Approve") DemoStore.Approve(d, id);
                else if (e.CommandName == "Complete") { if (b.Status != "Approved") throw new InvalidOperationException("Only approved bookings can be completed."); b.Status = "Completed"; }
                else if (e.CommandName == "Cancel") { if (b.Status != "Pending" && b.Status != "Approved") throw new InvalidOperationException("This booking cannot be cancelled."); if (b.Paid) throw new InvalidOperationException("A paid booking requires a refund before cancellation."); b.Status = "Cancelled"; }
            }, "Booking updated.");
            BindData(); if (pnlDetails.Visible) ShowDetails(id);
        }
    }
}
