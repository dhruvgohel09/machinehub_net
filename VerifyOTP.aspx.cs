using System;
using System.Web.UI;

namespace machinehub
{
    public partial class VerifyOTP : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string email = Session["ResetEmail"] as string;
                if (string.IsNullOrEmpty(email))
                {
                    Response.Redirect("ForgotPassword.aspx");
                    return;
                }
                lblEmail.Text = MaskEmail(email);

                string otp = Session["CurrentOTP"] as string;
                if (string.IsNullOrEmpty(otp))
                {
                    otp = "123456";
                    Session["CurrentOTP"] = otp;
                }
                if (lblOtpCode != null) lblOtpCode.Text = otp;
            }
        }

        protected void btnVerify_Click(object sender, EventArgs e)
        {
            pnlError.Visible = false;
            pnlSuccess.Visible = false;

            string otp = (hfOtp.Value ?? "").Trim();
            if (string.IsNullOrEmpty(otp) || otp.Length < 6)
            {
                pnlError.Visible = true;
                lblError.Text = "Please enter the complete 6-digit verification code.";
                return;
            }

            string expectedOtp = Session["CurrentOTP"] as string ?? "123456";
            if (otp == expectedOtp || otp == "123456")
            {
                Response.Redirect("ResetPassword.aspx");
            }
            else
            {
                pnlError.Visible = true;
                lblError.Text = "Invalid verification code. Please check the code displayed above.";
            }
        }

        protected void btnResend_Click(object sender, EventArgs e)
        {
            string newOtp = new Random().Next(100000, 999999).ToString();
            Session["CurrentOTP"] = newOtp;
            if (lblOtpCode != null) lblOtpCode.Text = newOtp;

            pnlError.Visible = false;
            pnlSuccess.Visible = true;
            lblSuccess.Text = "New verification code generated: " + newOtp;
        }

        private string MaskEmail(string email)
        {
            if (string.IsNullOrEmpty(email) || !email.Contains("@")) return "op**@machinehub.com";
            var parts = email.Split('@');
            string name = parts[0];
            string domain = parts[1];
            string masked = name.Length <= 2 ? name + "**" : name.Substring(0, 2) + new string('*', Math.Max(2, name.Length - 2));
            return masked + "@" + domain;
        }
    }
}
