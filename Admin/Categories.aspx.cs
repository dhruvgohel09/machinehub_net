// Page 04: Equipment Categories — Categories.aspx.cs
using System;
using System.Linq;
using System.Web.UI.WebControls;

namespace MachineHub
{
    public partial class Categories : AdminPage
    {
        public int CategoryCount, ActiveItemCount;
        public string TopCategory;
        protected override void OnLoad(EventArgs e) { base.OnLoad(e); BindData(); }
        private System.Collections.Generic.IEnumerable<CategoryItem> Filter(HubData d) => d.Categories.Where(x => Matches(x.Name) && (ddlStatus.SelectedValue == "" || (x.Active ? "Active" : "Inactive") == ddlStatus.SelectedValue));
        private void BindData()
        {
            var d = DemoStore.Read(); CategoryCount = d.Categories.Count;
            ActiveItemCount = d.Equipment.Count(x => d.Categories.Single(c => c.Id == x.CategoryId).Active);
            TopCategory = d.Categories.OrderByDescending(c => d.Bookings.Count(b => b.Status != "Cancelled" && d.Equipment.Any(x => x.Id == b.EquipmentId && x.CategoryId == c.Id))).FirstOrDefault()?.Name ?? "-";
            rptCategories.DataSource = Filter(d).Select(c => new { c.Id, c.Name, Items = d.Equipment.Count(x => x.CategoryId == c.Id), Rate = Money(d.Equipment.Where(x => x.CategoryId == c.Id).Select(x => x.PricePerDay).DefaultIfEmpty(0).Average()), Status = c.Active ? "Active" : "Inactive" });
            rptCategories.DataBind();
        }
        protected void Add_Click(object sender, EventArgs e) { pnlEditor.Visible = true; hdnId.Value = "0"; txtName.Text = ""; chkActive.Checked = true; }
        protected void Cancel_Click(object sender, EventArgs e) { pnlEditor.Visible = false; }
        protected void Filter_Changed(object sender, EventArgs e) { BindData(); }
        protected void Save_Click(object sender, EventArgs e)
        {
            if (Save(d =>
            {
                int id = int.Parse(hdnId.Value); string name = Required(txtName.Text, "Category name");
                if (d.Categories.Any(x => x.Id != id && x.Name.Equals(name, StringComparison.OrdinalIgnoreCase))) throw new InvalidOperationException("Category already exists.");
                if (!chkActive.Checked && d.Bookings.Any(b => b.Status == "Approved" && b.EndDate.Date >= DateTime.Today && d.Equipment.Any(x => x.Id == b.EquipmentId && x.CategoryId == id))) throw new InvalidOperationException("This category has approved bookings; finish them before deactivating it.");
                var c = id == 0 ? new CategoryItem { Id = d.Categories.Select(x => x.Id).DefaultIfEmpty(0).Max() + 1 } : d.Categories.Single(x => x.Id == id);
                c.Name = name; c.Active = chkActive.Checked; if (id == 0) d.Categories.Add(c);
            })) pnlEditor.Visible = false;
            BindData();
        }
        protected void Category_Command(object source, RepeaterCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "Edit") { var c = DemoStore.Read().Categories.Single(x => x.Id == id); hdnId.Value = id.ToString(); txtName.Text = c.Name; chkActive.Checked = c.Active; pnlEditor.Visible = true; }
            else if (e.CommandName == "Delete")
            {
                Save(d => { if (d.Equipment.Any(x => x.CategoryId == id)) throw new InvalidOperationException("Move or delete equipment in this category first."); d.Categories.RemoveAll(x => x.Id == id); }, "Category deleted.");
                BindData();
            }
        }
        protected void Export_Click(object sender, EventArgs e)
        {
            var d = DemoStore.Read();
            DownloadCsv("categories.csv", new[] { "Category", "Items", "Status" }, Filter(d).Select(c => new[] { c.Name, d.Equipment.Count(x => x.CategoryId == c.Id).ToString(), c.Active ? "Active" : "Inactive" }));
        }
    }
}
