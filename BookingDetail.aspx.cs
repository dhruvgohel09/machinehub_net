using System;
using System.Data;
using System.Web.UI;

namespace machinehub
{
    public partial class BookingDetail : Page
    {
        public string BookingId       { get; set; } = "#BKG-8892A";
        public string MachineName     { get; set; } = "JCB 3DX EcoXcellence";
        public string MachineCategory { get; set; } = "Backhoe Loader • Heavy Duty";
        public string MachineImage    { get; set; } = "Images/jcb.jpg";
        public string StatusText      { get; set; } = "Active Rental";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Request.IsAuthenticated)
            {
                Response.Redirect("Login.aspx?ReturnUrl=" + Server.UrlEncode(Request.RawUrl), false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            string resolvedId = (Request.QueryString["id"] ?? Session["BookingId"] as string ?? "").TrimStart('#');
            if (!string.IsNullOrEmpty(resolvedId))
            {
                try
                {
                    DataRow bkg = DbHelper.GetBookingById(resolvedId);
                    if (bkg != null)
                    {
                        BookingId       = "#" + bkg["BookingId"].ToString();
                        MachineName     = bkg["EquipmentName"].ToString();
                        MachineCategory = bkg["CategoryName"].ToString() + " • Heavy Duty";
                        StatusText      = bkg["Status"].ToString();
                        string img      = bkg["ImageUrl"] != DBNull.Value ? bkg["ImageUrl"].ToString() : "Images/jcb.jpg";
                        if (img.StartsWith("~/")) img = img.Substring(2);
                        MachineImage = img;
                    }
                }
                catch { }
            }
            else if (Session["BookingMachine"] != null)
            {
                MachineName = Session["BookingMachine"].ToString();
                if (Session["BookingCategory"] != null)
                    MachineCategory = Session["BookingCategory"].ToString() + " • Heavy Duty";
                if (Session["SelectedMachineImage"] != null)
                    MachineImage = Session["SelectedMachineImage"].ToString();
            }
        }
    }
}
