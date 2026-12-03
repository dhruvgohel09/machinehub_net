using System;
using System.Text.RegularExpressions;
using System.Web.UI;

namespace machinehub.Auth
{
    public partial class OtpVerification : Page
    {
        private const int OtpExpiryMinutes = 5;
        private const int MaxVerifyAttempts = 5;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string email = Session["RegisteredUserEmail"] as string ?? "user@machinehub.local";
                lblTargetEmail.Text = Server.HtmlEncode(MaskEmail(email));

                if (Session["AuthOtpCode"] == null)
                {
                    GenerateNewOtp();
                }
                else
                {
                    lblGeneratedOtp.Text = Server.HtmlEncode(Session["AuthOtpCode"].ToString());
                }
            }
        }

        protected void btnVerify_Click(object sender, EventArgs e)
        {
            pnlError.Visible = false;
            pnlSuccess.Visible = false;

            int attempts = Session["OtpVerifyAttempts"] == null ? 0 : (int)Session["OtpVerifyAttempts"];
            if (attempts >= MaxVerifyAttempts)
            {
                ShowError("Too many invalid OTP attempts. Please resend a new code.");
                return;
            }

            string enteredOtp = (hfOtp.Value ?? string.Empty).Trim();
            if (!Regex.IsMatch(enteredOtp, @"^\d{6}$"))
            {
                ShowError("Please enter a valid 6-digit verification code.");
                return;
            }

            string expectedOtp = Session["AuthOtpCode"] as string;
            object expiryObj = Session["AuthOtpExpiry"];

            if (string.IsNullOrEmpty(expectedOtp) || expiryObj == null)
            {
                ShowError("OTP session not found. Please click Resend OTP.");
                return;
            }

            DateTime expiryTime = (DateTime)expiryObj;
            if (DateTime.UtcNow > expiryTime)
            {
                ShowError("Verification code has expired. Please request a new OTP.");
                return;
            }

            if (!string.Equals(enteredOtp, expectedOtp, StringComparison.Ordinal))
            {
                Session["OtpVerifyAttempts"] = attempts + 1;
                ShowError("Incorrect verification code. Please try again.");
                return;
            }

            Session["OtpVerifyAttempts"] = 0;
            Session["IsOtpVerified"] = true;
            ShowSuccess("OTP verified successfully.");
        }

        protected void btnResend_Click(object sender, EventArgs e)
        {
            pnlError.Visible = false;
            string newOtp = GenerateNewOtp();
            Session["OtpVerifyAttempts"] = 0;
            ShowSuccess("A new 6-digit verification code has been generated: " + newOtp);
        }

        private string GenerateNewOtp()
        {
            string otp = new Random().Next(100000, 999999).ToString();
            Session["AuthOtpCode"] = otp;
            Session["AuthOtpExpiry"] = DateTime.UtcNow.AddMinutes(OtpExpiryMinutes);
            lblGeneratedOtp.Text = Server.HtmlEncode(otp);
            return otp;
        }

        private string MaskEmail(string email)
        {
            if (string.IsNullOrEmpty(email) || !email.Contains("@"))
            {
                return "us**@machinehub.local";
            }

            string[] parts = email.Split('@');
            string userPart = parts[0];
            string domainPart = parts[1];

            string maskedUser = userPart.Length <= 2
                ? userPart + "**"
                : userPart.Substring(0, 2) + new string('*', Math.Max(2, userPart.Length - 2));

            return maskedUser + "@" + domainPart;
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
