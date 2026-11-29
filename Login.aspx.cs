using System;
using System.Data;
using System.Web;
using System.Web.Security;
using System.Web.UI;

namespace machinehub
{
    public partial class Login : Page
    {
        public string LoginBgImage { get; set; } = "Images/login-bg.jpg";

        protected void Page_Load(object sender, EventArgs e)
        {
            LoginBgImage = DbHelper.GetSetting("LoginBgImage", "Images/login-bg.jpg");

            if (!IsPostBack && User.Identity.IsAuthenticated)
            {
                if (User.Identity.Name == "machinehub-admin" || DbHelper.IsUserAdmin(User.Identity.Name))
                {
                    if (User.Identity.Name != "machinehub-admin")
                        FormsAuthentication.SetAuthCookie("machinehub-admin", false);
                    Response.Redirect("Admin/Dashboard.aspx");
                }
                else
                    Response.Redirect("Default.aspx");
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string email = txtEmail.Text.Trim().ToLower();
            string password = txtPassword.Text;

            pnlError.Visible = false;
            pnlSuccess.Visible = false;

            if (string.IsNullOrEmpty(email))
            { ShowError("Please enter your email address."); return; }

            if (!IsValidEmail(email))
            { ShowError("Please enter a valid email address."); return; }

            if (string.IsNullOrEmpty(password))
            { ShowError("Please enter your password."); return; }

            int tries = Session["LoginTries"] == null ? 0 : (int)Session["LoginTries"];
            if (tries >= 5)
            { ShowError("Too many failed attempts. Please close the browser and try again later."); return; }

            // 1) Validate against SQL Database (MachineHubDB)
            string name = null;
            try { name = DbHelper.ValidateLogin(email, password); } catch { }

            // 2) Fallback: validate against UserStore (App_Data/users.txt) and sync into DB
            if (name == null)
            {
                name = UserStore.Validate(email, password);
                if (name != null)
                {
                    try
                    {
                        if (!DbHelper.UserExists(email))
                            DbHelper.CreateUser(email, name, UserStore.GetPhone(email), password, "Customer");
                        else
                            DbHelper.SetPassword(email, password);
                    }
                    catch { }
                }
            }

            if (name == null)
            {
                Session["LoginTries"] = tries + 1;
                ShowError("Invalid email or password.");
                return;
            }

            Session["LoginTries"] = 0;
            Session["UserName"] = name;
            string role = DbHelper.GetUserRole(email);
            Session["UserRole"] = role;

            FormsAuthentication.SetAuthCookie(email, false);

            try
            {
                DataRow userRow = DbHelper.GetUserByEmail(email);
                if (userRow != null)
                {
                    int userId = (int)userRow["UserId"];
                    string sessionId = "SESS-" + DateTime.Now.ToString("yyyyMMddHHmmss");
                    DbHelper.LogSession(sessionId, userId, email, name, Request.UserHostAddress);
                }
            }
            catch { }

            string ret = Request.QueryString["ReturnUrl"];
            if (!string.IsNullOrEmpty(ret) && Url.IsLocal(ret))
            {
                Response.Redirect(ret);
                return;
            }

            if (role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                FormsAuthentication.SetAuthCookie("machinehub-admin", false);
                Response.Redirect("Admin/Dashboard.aspx");
            }
            else
                Response.Redirect("Default.aspx");
        }

        private void ShowError(string msg)
        {
            pnlError.Visible = true;
            lblError.Text = msg;
        }

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            try
            {
                var regex = new System.Text.RegularExpressions.Regex(
                    @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");
                if (!regex.IsMatch(email)) return false;
                return new System.Net.Mail.MailAddress(email).Address == email;
            }
            catch { return false; }
        }
    }

    internal static class Url
    {
        public static bool IsLocal(string url)
        {
            if (string.IsNullOrEmpty(url)) return false;
            return (url.StartsWith("/") && !url.StartsWith("//") && !url.StartsWith("/\\"))
                || (!url.Contains("://") && !url.StartsWith("//") && !url.Contains(":") && !url.Contains("\\"));
        }
    }
}
