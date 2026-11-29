using System;
using System.Data;
using System.Web.UI;

namespace machinehub
{
    public partial class MyBookings : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Request.IsAuthenticated)
            {
                Response.Redirect("Login.aspx?ReturnUrl=" + Server.UrlEncode(Request.RawUrl), false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
            {
                try
                {
                    DataTable dt = DbHelper.GetBookingsByUser(User.Identity.Name);
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        pnlDbBookings.Visible = true;
                        rptDbBookings.DataSource = dt;
                        rptDbBookings.DataBind();
                    }
                }
                catch { }
            }
        }
    }
}
