using System;
using System.Text.RegularExpressions;
using System.Web.UI;

namespace machinehub.Auth
{
    public partial class UserLogin : Page
    {
        private const int MaxFailedAttempts = 5;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                pnlError.Visible = false;
                pnlSuccess.Visible = false;
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            pnlError.Visible = false;
            pnlSuccess.Visible = false;

            string email = txtEmail.Text.Trim().ToLowerInvariant();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(email))
            {
                ShowError("Please enter your email address.");
                return;
            }

            if (!IsValidEmail(email))
            {
                ShowError("Please enter a valid email address.");
                return;
            }

            if (string.IsNullOrEmpty(password) || password.Length < 8)
            {
                ShowError("Password must be at least 8 characters long.");
                return;
            }

            int failedAttempts = Session["AuthLoginAttempts"] == null ? 0 : (int)Session["AuthLoginAttempts"];
            if (failedAttempts >= MaxFailedAttempts)
            {
                ShowError("Maximum login attempts reached. Please try again later.");
                return;
            }

            string registeredEmail = Session["RegisteredUserEmail"] as string;
            string registeredPassword = Session["RegisteredUserPassword"] as string;

            bool isValidUser = !string.IsNullOrEmpty(registeredEmail)
                && string.Equals(email, registeredEmail, StringComparison.OrdinalIgnoreCase)
                && string.Equals(password, registeredPassword, StringComparison.Ordinal);

            if (!isValidUser)
            {
                Session["AuthLoginAttempts"] = failedAttempts + 1;
                ShowError("Invalid email or password.");
                return;
            }

            Session["AuthLoginAttempts"] = 0;
            Session["AuthenticatedEmail"] = email;
            Session["RememberLogin"] = chkRememberMe.Checked;

            ShowSuccess("Login successful. Welcome back, " + email + "!");
        }

        private bool IsValidEmail(string email)
        {
            return Regex.IsMatch(email, @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");
        }

        private void ShowError(string message)
        {
            pnlError.Visible = true;
            lblError.Text = Server.HtmlEncode(message);
        }

        private void ShowSuccess(string message)
        {
            pnlSuccess.Visible = true;
            lblSuccess.Text = Server.HtmlEncode(message);
        }
    }
}
