using System;
using System.IO;
using System.Web.Security;
using System.Web.UI;

namespace machinehub
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString["logout"] == "1")
            {
                FormsAuthentication.SignOut();
                Session.Clear();
                Response.Redirect("Default.aspx");
            }
        }

        protected string CurrentUserName
        {
            get
            {
                if (Page.User != null && Page.User.Identity.IsAuthenticated && Page.User.Identity.Name == "machinehub-admin")
                    return "Admin";
                return (Session["UserName"] as string)
                       ?? (Page.User != null && Page.User.Identity.IsAuthenticated ? Page.User.Identity.Name : "");
            }
        }

        protected bool IsAdmin()
        {
            if (!Request.IsAuthenticated) return false;
            if (Page.User != null && Page.User.Identity.Name == "machinehub-admin") return true;
            string role = Session["UserRole"] as string;
            if (!string.IsNullOrEmpty(role))
                return role.Equals("Admin", StringComparison.OrdinalIgnoreCase);

            bool isAdmin = DbHelper.IsUserAdmin(Page.User.Identity.Name);
            Session["UserRole"] = isAdmin ? "Admin" : "Customer";
            return isAdmin;
        }

        protected string Active(string page)
        {
            string current = Path.GetFileName(Request.Path);
            if (string.IsNullOrEmpty(current) || !current.Contains(".")) current = current + ".aspx";
            if (page == "MyBookings.aspx" && current.Equals("BookingDetail.aspx", StringComparison.OrdinalIgnoreCase)) return "active";
            if (page == "Machines.aspx" && (current.Equals("EquipmentDetail.aspx", StringComparison.OrdinalIgnoreCase) || current.Equals("Gallery.aspx", StringComparison.OrdinalIgnoreCase))) return "active";
            return current.Equals(page, StringComparison.OrdinalIgnoreCase) ? "active" : "";
        }

        public bool IsUserLoggedIn()
        {
            return Request.IsAuthenticated;
        }
    }
}