// Common sidebar, header, search and logout for all admin pages.
using System;
using System.Web;
using System.Web.Security;
using System.Web.UI;

namespace MachineHub
{
    public partial class AdminMaster : MasterPage
    {
        private AdminProfile profile;
        public AdminProfile AdminUser => profile ?? (profile = DemoStore.Read().Admin);
        public string Active(string page) => Request.AppRelativeCurrentExecutionFilePath.EndsWith("/" + page + ".aspx", StringComparison.OrdinalIgnoreCase) ? "active" : "";
        public string Icon(string name) => "<svg class=\"icon\" aria-hidden=\"true\"><use href=\"" + ResolveUrl("~/Content/icons.svg") + "#" + name + "\" /></svg>";

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!IsPostBack) txtSearch.Text = Request.QueryString["q"] ?? "";
        }

        public void ShowNotice(string message, bool success)
        {
            litNotice.Text = "<div class=\"notice " + (success ? "success" : "error") + "\" role=\"status\">" + HttpUtility.HtmlEncode(message) + "</div>";
        }

        protected void Search_Click(object sender, EventArgs e)
        {
            Response.Redirect(Request.Path + "?q=" + HttpUtility.UrlEncode(txtSearch.Text.Trim()));
        }

        protected void Logout_Click(object sender, EventArgs e)
        {
            FormsAuthentication.SignOut();
            Session.Abandon();
            Response.Redirect(ResolveUrl("~/Admin/Login.aspx"));
        }
    }
}
