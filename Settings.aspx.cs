using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Web.UI;

namespace machinehub
{
    public partial class Settings : Page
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
                string email = User.Identity.Name ?? string.Empty;
                string name  = Session["UserName"] as string;
                string phone = "";

                try
                {
                    DataRow userRow = DbHelper.GetUserByEmail(email);
                    if (userRow != null)
                    {
                        if (string.IsNullOrWhiteSpace(name))
                            name = userRow["FullName"].ToString();
                        phone = userRow["Phone"].ToString();
                    }
                }
                catch { }

                if (string.IsNullOrWhiteSpace(name)) name = UserStore.GetName(email);
                if (string.IsNullOrWhiteSpace(phone)) phone = UserStore.GetPhone(email);

                if (!string.IsNullOrWhiteSpace(name)) txtFullName.Text = name;
                lblUserDisplayName.Text = string.IsNullOrWhiteSpace(name) ? email : name;
                txtEmail.Text           = email;
                txtEmail.ReadOnly       = true;
                txtPhone.Text           = phone;
                lblUserPhone.Text       = phone;
                txtCompany.Text         = Session["UserCompany"] as string ?? string.Empty;
                txtAddress.Text         = Session["UserAddress"] as string ?? string.Empty;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            pnlSuccess.Visible = false;
            string name  = txtFullName.Text.Trim();
            string phone = Regex.Replace(txtPhone.Text.Trim(), @"[\s()+-]", "");
            string email = User.Identity.Name ?? string.Empty;

            if (!Regex.IsMatch(name, @"^[a-zA-Z][a-zA-Z .'-]{2,49}$"))
            {
                ShowError("Enter a valid full name (3–50 characters).");
                return;
            }
            if (!Regex.IsMatch(phone, @"^[6-9][0-9]{9}$"))
            {
                ShowError("Enter a valid 10-digit Indian mobile number.");
                return;
            }
            if (txtCompany.Text.Trim().Length > 100 || txtAddress.Text.Trim().Length > 250)
            {
                ShowError("Company name or address is too long.");
                return;
            }

            bool saved = false;
            try
            {
                if (DbHelper.UserExists(email))
                {
                    DbHelper.UpdateUserProfile(email, name, phone);
                    saved = true;
                }
            }
            catch { }

            if (UserStore.UpdateProfile(email, name, phone))
                saved = true;

            if (!saved)
            {
                ShowError("We could not save your profile. Please sign in again and retry.");
                return;
            }

            Session["UserName"]    = name;
            Session["UserCompany"] = txtCompany.Text.Trim();
            Session["UserAddress"] = txtAddress.Text.Trim();
            txtPhone.Text          = phone;
            lblUserDisplayName.Text = name;
            lblUserPhone.Text      = phone;
            pnlError.Visible       = false;
            pnlSuccess.Visible     = true;
            lblSuccess.Text        = "Profile changes saved successfully.";
        }

        private void ShowError(string message)
        {
            pnlError.Visible = true;
            lblError.Text    = message;
        }
    }
}
