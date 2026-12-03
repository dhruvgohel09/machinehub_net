using System;
using System.Text.RegularExpressions;
using System.Web.UI;

namespace machinehub.Auth
{
    public partial class UserRegister : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                pnlError.Visible = false;
                pnlSuccess.Visible = false;
            }
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            pnlError.Visible = false;
            pnlSuccess.Visible = false;

            string fullName = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim().ToLowerInvariant();
            string phone = txtPhone.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (!Regex.IsMatch(fullName, @"^[a-zA-Z\s]{3,50}$"))
            {
                ShowError("Full name must contain 3 to 50 alphabetic characters.");
                return;
            }

            if (!Regex.IsMatch(email, @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"))
            {
                ShowError("Please enter a valid email address.");
                return;
            }

            if (!Regex.IsMatch(phone, @"^[6-9]\d{9}$"))
            {
                ShowError("Please enter a valid 10-digit mobile number.");
                return;
            }

            if (!IsStrongPassword(password))
            {
                ShowError("Password must include 8+ characters with uppercase, lowercase, number, and symbol.");
                return;
            }

            if (!string.Equals(password, confirmPassword, StringComparison.Ordinal))
            {
                ShowError("Password and confirm password do not match.");
                return;
            }

            if (!chkAcceptTerms.Checked)
            {
                ShowError("Please confirm your registration details before submitting.");
                return;
            }

            string existingEmail = Session["RegisteredUserEmail"] as string;
            if (!string.IsNullOrEmpty(existingEmail) &&
                string.Equals(existingEmail, email, StringComparison.OrdinalIgnoreCase))
            {
                ShowError("An account with this email is already registered.");
                return;
            }

            Session["RegisteredUserName"] = fullName;
            Session["RegisteredUserEmail"] = email;
            Session["RegisteredUserPhone"] = phone;
            Session["RegisteredUserPassword"] = password;

            ClearForm();
            ShowSuccess("Account registered successfully for " + email + ".");
        }

        private bool IsStrongPassword(string password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < 8)
            {
                return false;
            }

            return Regex.IsMatch(password, @"[A-Z]")
                && Regex.IsMatch(password, @"[a-z]")
                && Regex.IsMatch(password, @"\d")
                && Regex.IsMatch(password, @"[@$!%*?&#_]");
        }

        private void ClearForm()
        {
            txtFullName.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtPhone.Text = string.Empty;
            txtPassword.Text = string.Empty;
            txtConfirmPassword.Text = string.Empty;
            chkAcceptTerms.Checked = false;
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
