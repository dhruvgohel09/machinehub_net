// Authentication and shared helpers for every admin page.
using System;
using System.Globalization;
using System.Linq;
using System.Net.Mail;
using System.Web;
using System.Web.Security;
using System.Web.UI;

namespace MachineHub
{
    public class AdminPage : Page
    {
        protected override void OnInit(EventArgs e)
        {
            if (!Request.IsAuthenticated || User.Identity.Name != "machinehub-admin")
                Response.Redirect(ResolveUrl("~/Admin/Login.aspx"), true);
            if (Session != null) { if (Session["_vsk"] == null) Session["_vsk"] = "init"; ViewStateUserKey = Session.SessionID; }
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            base.OnInit(e);
        }

        protected string Search => (Request.QueryString["q"] ?? "").Trim();
        protected bool Matches(string text) => string.IsNullOrEmpty(Search) || (text ?? "").IndexOf(Search, StringComparison.OrdinalIgnoreCase) >= 0;
        public string E(object value) => HttpUtility.HtmlEncode(Convert.ToString(value, CultureInfo.InvariantCulture));
        public string Badge(object value) => (Convert.ToString(value) ?? "").ToLowerInvariant().Replace(" ", "-");
        public string Money(decimal value) => DemoStore.Money(value);

        protected bool Save(Action<HubData> mutation, string success = "Changes saved successfully.")
        {
            try { DemoStore.Update(mutation); Notice(success, true); return true; }
            catch (InvalidOperationException ex) { Notice(ex.Message, false); return false; }
        }

        protected void Notice(string message, bool success = false)
        {
            var layout = Master as AdminMaster;
            if (layout != null) layout.ShowNotice(message, success);
        }

        protected static string Required(string value, string field)
        {
            string s = (value ?? "").Trim();
            if (s.Length == 0 || s.Length > 200) throw new InvalidOperationException(field + " is required and must be at most 200 characters.");
            return s;
        }

        protected static string Email(string value)
        {
            string s = Required(value, "Email address");
            try { if (new MailAddress(s).Address != s) throw new FormatException(); }
            catch (FormatException) { throw new InvalidOperationException("Enter a valid email address."); }
            return s;
        }

        protected void DownloadCsv(string filename, string[] headers, System.Collections.Generic.IEnumerable<string[]> rows)
        {
            byte[] bytes = DemoStore.Csv(headers, rows);
            Response.Clear();
            Response.ContentType = "text/csv; charset=utf-8";
            Response.AddHeader("Content-Disposition", "attachment; filename=" + filename);
            Response.BinaryWrite(bytes);
            Response.End();
        }
    }
}
