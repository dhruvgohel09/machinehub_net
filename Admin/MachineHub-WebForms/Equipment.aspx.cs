// Page 03: Equipment Inventory — Equipment.aspx.cs
using System;
using System.Globalization;
using System.Linq;
using System.Web.UI.WebControls;

namespace MachineHub
{
    public partial class Equipment : AdminPage
    {
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!IsPostBack)
            {
                var d = DemoStore.Read();
                ddlCategory.DataSource = d.Categories;
                ddlCategory.DataTextField = "Name"; ddlCategory.DataValueField = "Id"; ddlCategory.DataBind();
                ddlFilterCategory.DataSource = d.Categories;
                ddlFilterCategory.DataTextField = "Name"; ddlFilterCategory.DataValueField = "Id"; ddlFilterCategory.DataBind();
                ddlFilterCategory.Items.Insert(0, new ListItem("All Categories", ""));
                if (Request.QueryString["add"] == "1") OpenEditor();
            }
            BindData();
        }

        private void BindData()
        {
            var d = DemoStore.Read();
            rptEquipment.DataSource = d.Equipment.Where(x => (Matches(x.Name) || Matches(x.Code) || Matches(x.Location)) && (ddlFilterCategory.SelectedValue == "" || x.CategoryId.ToString() == ddlFilterCategory.SelectedValue) && (ddlFilterStatus.SelectedValue == "" || DemoStore.Availability(d, x) == ddlFilterStatus.SelectedValue))
                .Select(x => new { x.Id, x.Name, x.Code, Category = DemoStore.CategoryName(d, x.CategoryId), x.Location, Price = Money(x.PricePerDay), Status = DemoStore.Availability(d, x) });
            rptEquipment.DataBind();
        }

        private void OpenEditor(EquipmentItem item = null)
        {
            pnlEditor.Visible = true; hdnId.Value = (item?.Id ?? 0).ToString();
            litEditorTitle.Text = item == null ? "Add Equipment" : "Edit Equipment";
            txtName.Text = item?.Name ?? ""; txtCode.Text = item?.Code ?? ""; txtLocation.Text = item?.Location ?? "";
            txtPrice.Text = (item?.PricePerDay ?? 0).ToString(CultureInfo.InvariantCulture);
            if (item != null) ddlCategory.SelectedValue = item.CategoryId.ToString();
            ddlAvailability.SelectedValue = item?.Status ?? "Available";
        }
        protected void Add_Click(object sender, EventArgs e) { OpenEditor(); }
        protected void Cancel_Click(object sender, EventArgs e) { pnlEditor.Visible = false; }
        protected void Filter_Changed(object sender, EventArgs e) { BindData(); }

        protected void Save_Click(object sender, EventArgs e)
        {
            bool saved = Save(d =>
            {
                int id;
                if (!int.TryParse(hdnId.Value, out id)) throw new InvalidOperationException("Invalid equipment.");
                decimal price;
                if (!decimal.TryParse(txtPrice.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out price) || price <= 0 || price > 10000000) throw new InvalidOperationException("Enter a valid daily price greater than zero.");
                string code = Required(txtCode.Text, "Equipment code");
                if (d.Equipment.Any(x => x.Id != id && x.Code.Equals(code, StringComparison.OrdinalIgnoreCase))) throw new InvalidOperationException("Equipment code already exists.");
                int categoryId = int.Parse(ddlCategory.SelectedValue);
                if (!d.Categories.Any(x => x.Id == categoryId)) throw new InvalidOperationException("Choose a valid category.");
                var item = id == 0 ? new EquipmentItem { Id = d.Equipment.Select(t => t.Id).DefaultIfEmpty(0).Max() + 1 } : d.Equipment.Single(t => t.Id == id);
                if (ddlAvailability.SelectedValue == "Maintenance" && d.Bookings.Any(b => b.EquipmentId == item.Id && b.Status == "Approved" && b.EndDate.Date >= DateTime.Today)) throw new InvalidOperationException("Complete or cancel approved bookings before marking this machine for maintenance.");
                item.Name = Required(txtName.Text, "Equipment name"); item.Code = code; item.Location = Required(txtLocation.Text, "Location");
                item.CategoryId = categoryId; item.PricePerDay = price; item.Status = ddlAvailability.SelectedValue;
                if (id == 0) d.Equipment.Add(item);
            });
            if (saved) pnlEditor.Visible = false;
            BindData();
        }

        protected void Equipment_Command(object source, RepeaterCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "Edit") OpenEditor(DemoStore.Read().Equipment.Single(x => x.Id == id));
            else if (e.CommandName == "Delete")
            {
                Save(d =>
                {
                    if (d.Bookings.Any(x => x.EquipmentId == id)) throw new InvalidOperationException("Equipment with booking history cannot be deleted.");
                    d.Equipment.RemoveAll(x => x.Id == id);
                }, "Equipment deleted.");
                BindData();
            }
        }
    }
}
