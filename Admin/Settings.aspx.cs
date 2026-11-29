// Page 09: Administrator Profile and Settings — Settings.aspx.cs
using System;
using System.Web.Security;

namespace MachineHub
{
    public partial class Settings : AdminPage
    {
        public AdminProfile AdminUser;
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e); AdminUser = DemoStore.Read().Admin;
            if (!IsPostBack) { txtName.Text = AdminUser.Name; txtEmail.Text = AdminUser.Email; txtPhone.Text = AdminUser.Phone; txtLocation.Text = AdminUser.Location; }
        }
        private void CloseEditors() { pnlProfile.Visible = pnlPassword.Visible = pnlHelp.Visible = false; }
        protected void Edit_Click(object sender, EventArgs e)
        {
            CloseEditors();
            AdminUser = DemoStore.Read().Admin;
            txtName.Text = AdminUser.Name;
            txtEmail.Text = AdminUser.Email;
            txtPhone.Text = AdminUser.Phone;
            txtLocation.Text = AdminUser.Location;
            pnlProfile.Visible = true;
        }
        protected void Password_Click(object sender, EventArgs e) { CloseEditors(); pnlPassword.Visible = true; }
        protected void Help_Click(object sender, EventArgs e) { CloseEditors(); pnlHelp.Visible = true; }
        protected void Close_Click(object sender, EventArgs e) { CloseEditors(); }
        protected void SaveProfile_Click(object sender, EventArgs e)
        {
            if (Save(d => { d.Admin.Name = Required(txtName.Text, "Name"); d.Admin.Email = Email(txtEmail.Text); d.Admin.Phone = Required(txtPhone.Text, "Phone"); d.Admin.Location = Required(txtLocation.Text, "Location"); }))
            {
                CloseEditors(); AdminUser = DemoStore.Read().Admin;
            }
        }
        protected void SavePassword_Click(object sender, EventArgs e)
        {
            if (Save(d =>
            {
                if (!DemoStore.CheckPassword(txtCurrent.Text, d.Admin.PasswordHash)) throw new InvalidOperationException("Current password is incorrect.");
                if (txtNew.Text.Length < 8 || txtNew.Text.Length > 128) throw new InvalidOperationException("Use a new password between 8 and 128 characters.");
                if (txtNew.Text != txtConfirm.Text) throw new InvalidOperationException("New password and confirmation do not match.");
                d.Admin.PasswordHash = DemoStore.HashPassword(txtNew.Text);
            }, "Password updated. Use your new password the next time you sign in.")) CloseEditors();
        }
        protected void Logout_Click(object sender, EventArgs e) { FormsAuthentication.SignOut(); Session.Abandon(); Response.Redirect(ResolveUrl("~/Admin/Login.aspx")); }
    }
}
