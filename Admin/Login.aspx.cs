// Page 01: Admin Login — Login.aspx.cs
using System;
using System.Web;
using System.Web.Security;
using System.Web.UI;

namespace MachineHub
{
    public partial class Login : Page
    {
        protected override void OnInit(EventArgs e)
        {
            if (Session != null) { if (Session["_vsk"] == null) Session["_vsk"] = "init"; ViewStateUserKey = Session.SessionID; }
            base.OnInit(e);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!IsPostBack && Request.IsAuthenticated && User.Identity.Name == "machinehub-admin")
                Response.Redirect("Dashboard.aspx");
        }

        protected void Login_Click(object sender, EventArgs e)
        {
            DateTime? lockedUntil = Session["LoginLockedUntil"] as DateTime?;
            if (lockedUntil.HasValue && lockedUntil.Value > DateTime.UtcNow)
            {
                lblMessage.Text = "Please wait a minute before trying again.";
                return;
            }
            if (lockedUntil.HasValue)
            {
                Session.Remove("LoginLockedUntil");
                Session.Remove("LoginFailures");
            }
            var admin = DemoStore.Read().Admin;
            if (!string.Equals(txtEmail.Text.Trim(), admin.Email, StringComparison.OrdinalIgnoreCase) || !DemoStore.CheckPassword(txtPassword.Text, admin.PasswordHash))
            {
                int failures = (int)(Session["LoginFailures"] ?? 0) + 1;
                Session["LoginFailures"] = failures;
                if (failures >= 6) Session["LoginLockedUntil"] = DateTime.UtcNow.AddMinutes(1);
                lblMessage.Text = "Invalid email address or password.";
                return;
            }
            Session.Clear();
            Session["_vsk"] = Guid.NewGuid().ToString("N");
            FormsAuthentication.SetAuthCookie("machinehub-admin", chkRemember.Checked);
            Response.Redirect("Dashboard.aspx");
        }

        protected void Forgot_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "Contact the Machine Hub administrator to request a password reset.";
        }
    }
}
