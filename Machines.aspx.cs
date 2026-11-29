using System;
using System.Data;
using System.Web.UI;

namespace machinehub
{
    public partial class Machines : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string cat = (Request.QueryString["cat"] ?? "").Trim();
                string q   = (Request.QueryString["q"] ?? "").Trim();
                if (!string.IsNullOrEmpty(cat) || !string.IsNullOrEmpty(q))
                {
                    // Switch directly to live DB table view when filtering by category or search query
                    btnGrid.CssClass         = "mh-view-btn";
                    btnTable.CssClass        = "mh-view-btn active";
                    pnlMachinesGrid.Visible  = false;
                    pnlMachinesTable.Visible = true;
                }
                BindMachines();
            }
        }

        protected void ddlSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnGrid.CssClass         = "mh-view-btn";
            btnTable.CssClass        = "mh-view-btn active";
            pnlMachinesGrid.Visible  = false;
            pnlMachinesTable.Visible = true;
            BindMachines();
        }

        protected void btnGrid_Click(object sender, EventArgs e)
        {
            btnGrid.CssClass         = "mh-view-btn active";
            btnTable.CssClass        = "mh-view-btn";
            pnlMachinesGrid.Visible  = true;
            pnlMachinesTable.Visible = false;
            BindMachines();
        }

        protected void btnTable_Click(object sender, EventArgs e)
        {
            btnGrid.CssClass         = "mh-view-btn";
            btnTable.CssClass        = "mh-view-btn active";
            pnlMachinesGrid.Visible  = false;
            pnlMachinesTable.Visible = true;
            BindMachines();
        }

        public DataTable GetMachinesDataTable()
        {
            return DbHelper.GetMachines();
        }

        private void BindMachines()
        {
            DataTable dt = GetMachinesDataTable();
            DataView  dv = dt.DefaultView;

            string cat = (Request.QueryString["cat"] ?? "").Trim().ToLower();
            string q   = (Request.QueryString["q"] ?? "").Trim().Replace("'", "''");

            if (!string.IsNullOrEmpty(cat))
            {
                string catMap = cat;
                if (cat == "aerial")      catMap = "Aerial Lifts";
                else if (cat == "material")   catMap = "Material Handling";
                else if (cat == "generators") catMap = "Generators";
                else if (cat == "jcb")        catMap = "JCB";

                if (cat == "jcb")
                    dv.RowFilter = "Brand LIKE '%JCB%'";
                else
                    dv.RowFilter = string.Format("Category LIKE '%{0}%' OR Model LIKE '%{0}%'", catMap.Replace("'", "''"));
            }
            else if (!string.IsNullOrEmpty(q))
            {
                dv.RowFilter = string.Format("Model LIKE '%{0}%' OR Brand LIKE '%{0}%' OR Category LIKE '%{0}%' OR Location LIKE '%{0}%'", q);
            }

            string sort = ddlSort != null ? ddlSort.SelectedValue : "recommended";
            if (sort == "low-to-high")
                dv.Sort = "DailyRateVal ASC";
            else if (sort == "high-to-low")
                dv.Sort = "DailyRateVal DESC";

            rptMachinesTable.DataSource = dv;
            rptMachinesTable.DataBind();
        }

        public static string FormatDailyRate(object rateObj, object valObj = null)
        {
            if (rateObj == null && valObj == null) return "0";
            if (valObj != null && valObj != DBNull.Value && int.TryParse(valObj.ToString(), out int val) && val > 0)
            {
                return val.ToString("N0");
            }
            string s = (rateObj ?? "").ToString().Trim();
            s = s.Replace("â‚¹", "").Replace("â", "").Replace("‚", "").Replace("¹", "").Replace("₹", "").Trim();
            return s;
        }
    }
}
