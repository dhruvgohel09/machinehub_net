// Page 05: Customers — Customers.aspx.cs
using System;
using System.Linq;
using System.Web.UI.WebControls;

namespace MachineHub
{
    public partial class Customers : AdminPage
    {
        protected override void OnLoad(EventArgs e) { base.OnLoad(e); BindData(); }
        private System.Collections.Generic.IEnumerable<CustomerItem> Filter(HubData d) => d.Customers.Where(x => (Matches(x.Name) || Matches(x.Email) || Matches(x.Phone)) && (ddlStatus.SelectedValue == "" || (x.Active ? "Active" : "Inactive") == ddlStatus.SelectedValue));
        private void BindData()
        {
            var d = DemoStore.Read();
            rptCustomers.DataSource = Filter(d).Select(x => new { x.Id, x.Name, Initials = DemoStore.Initials(x.Name), x.Email, x.Phone, Bookings = d.Bookings.Count(b => b.CustomerId == x.Id), Status = x.Active ? "Active" : "Inactive" });
            rptCustomers.DataBind();
        }
        protected void Add_Click(object sender, EventArgs e) { hdnId.Value = "0"; txtName.Text = txtEmail.Text = txtPhone.Text = txtCompany.Text = ""; chkActive.Checked = true; pnlEditor.Visible = true; }
        protected void Cancel_Click(object sender, EventArgs e) { pnlEditor.Visible = false; }
        protected void Filter_Changed(object sender, EventArgs e) { BindData(); }
        protected void Save_Click(object sender, EventArgs e)
        {
            if (Save(d =>
            {
                int id = int.Parse(hdnId.Value); string email = Email(txtEmail.Text);
                if (d.Customers.Any(x => x.Id != id && x.Email.Equals(email, StringComparison.OrdinalIgnoreCase))) throw new InvalidOperationException("A customer with this email already exists.");
                if (!chkActive.Checked && d.Bookings.Any(b => b.CustomerId == id && b.Status == "Approved" && b.EndDate.Date >= DateTime.Today)) throw new InvalidOperationException("Complete approved bookings before deactivating this customer.");
                var item = id == 0 ? new CustomerItem { Id = d.Customers.Select(c => c.Id).DefaultIfEmpty(0).Max() + 1 } : d.Customers.Single(c => c.Id == id);
                item.Name = Required(txtName.Text, "Customer name"); item.Email = email; item.Phone = Required(txtPhone.Text, "Phone");
                if (txtCompany.Text.Length > 200) throw new InvalidOperationException("Company name is too long.");
                item.Company = txtCompany.Text.Trim(); item.Active = chkActive.Checked; if (id == 0) d.Customers.Add(item);
            })) pnlEditor.Visible = false;
            BindData();
        }
        protected void Customer_Command(object source, RepeaterCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "Edit") { var x = DemoStore.Read().Customers.Single(c => c.Id == id); hdnId.Value = id.ToString(); txtName.Text = x.Name; txtEmail.Text = x.Email; txtPhone.Text = x.Phone; txtCompany.Text = x.Company; chkActive.Checked = x.Active; pnlEditor.Visible = true; }
            else if (e.CommandName == "Delete")
            {
                Save(d => { if (d.Bookings.Any(b => b.CustomerId == id)) throw new InvalidOperationException("A customer with booking history cannot be deleted."); d.Customers.RemoveAll(c => c.Id == id); }, "Customer deleted.");
                BindData();
            }
        }
        protected void Export_Click(object sender, EventArgs e) { var d = DemoStore.Read(); DownloadCsv("customers.csv", new[] { "Name", "Email", "Phone", "Company", "Status" }, Filter(d).Select(c => new[] { c.Name, c.Email, c.Phone, c.Company, c.Active ? "Active" : "Inactive" })); }
    }
}
