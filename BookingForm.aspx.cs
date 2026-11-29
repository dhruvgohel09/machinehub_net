using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Web.UI;

namespace machinehub
{
    public partial class BookingForm : Page
    {
        public string MachineName     { get; set; } = "JCB 3DX EcoXcellence";
        public string MachineCategory { get; set; } = "Backhoe Loader";
        public string MachineImage    { get; set; } = "Images/jcb.jpg";
        public string BookingDates    { get; set; } = "Oct 14 - Oct 18, 2026";
        public string BookingDuration { get; set; } = "5 Days";
        public string RentalFee       { get; set; } = "25,000";
        public string DeliveryFee     { get; set; } = "3,500";
        public string Taxes           { get; set; } = "5,130";
        public string TotalAmount     { get; set; } = "33,630";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Request.IsAuthenticated)
            {
                Response.Redirect("Login.aspx?ReturnUrl=" + Server.UrlEncode(Request.RawUrl), false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (Session["BookingMachine"]     != null) MachineName     = Session["BookingMachine"].ToString();
            if (Session["BookingCategory"]    != null) MachineCategory = Session["BookingCategory"].ToString();
            if (Session["SelectedMachineImage"] != null) MachineImage  = Session["SelectedMachineImage"].ToString();
            if (Session["BookingDates"]       != null) BookingDates    = Session["BookingDates"].ToString();
            if (Session["BookingDuration"]    != null) BookingDuration = Session["BookingDuration"].ToString();
            if (Session["BookingRentalFee"]   != null) RentalFee       = Session["BookingRentalFee"].ToString();
            if (Session["BookingDelivery"]    != null) DeliveryFee     = Session["BookingDelivery"].ToString();
            if (Session["BookingTaxes"]       != null) Taxes           = Session["BookingTaxes"].ToString();
            if (Session["BookingTotal"]       != null) TotalAmount     = Session["BookingTotal"].ToString();

            if (!IsPostBack)
            {
                string userName = Session["UserName"] as string;
                if (!string.IsNullOrEmpty(userName))
                    txtFullName.Text = userName;

                if (User.Identity.IsAuthenticated)
                    txtEmail.Text = User.Identity.Name;
            }
        }

        protected void btnProceed_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string fullName = txtFullName.Text.Trim();
            string email    = txtEmail.Text.Trim();
            string phone    = txtPhone.Text.Trim();
            string street   = txtStreet.Text.Trim();
            string city     = txtCity.Text.Trim();
            string state    = ddlState.SelectedValue;
            string pin      = txtPin.Text.Trim();
            string landmark = txtLandmark.Text.Trim();
            string project  = txtProject.Text.Trim();

            pnlError.Visible   = false;
            pnlSuccess.Visible = false;

            if (!Regex.IsMatch(fullName, @"^[a-zA-Z\s]{3,50}$"))
            { ShowError("Please enter a valid full name."); return; }

            if (!IsValidEmail(email))
            { ShowError("Please enter a valid email."); return; }

            if (!Regex.IsMatch(phone, @"^[6-9]\d{9}$"))
            { ShowError("Please enter a valid 10-digit mobile."); return; }

            if (street.Length < 5 || street.Length > 200)
            { ShowError("Please enter a complete street address (5–200 characters)."); return; }

            if (!Regex.IsMatch(city, @"^[a-zA-Z .'-]{2,60}$"))
            { ShowError("Please enter a valid city name."); return; }

            if (string.IsNullOrWhiteSpace(state) || ddlState.Items.FindByValue(state) == null)
            { ShowError("Please select a valid state."); return; }

            if (!Regex.IsMatch(pin, @"^[1-9][0-9]{5}$"))
            { ShowError("Please enter a valid 6-digit PIN."); return; }

            Session["BookingFullName"] = fullName;
            Session["BookingEmail"]    = email;
            Session["BookingPhone"]    = phone;
            Session["BookingStreet"]   = street;
            Session["BookingCity"]     = city;
            Session["BookingState"]    = state;
            Session["BookingPin"]      = pin;
            Session["BookingLandmark"] = landmark;
            Session["BookingProject"]  = project;

            // Persist booking to MachineHubDB
            try
            {
                string authEmail = User.Identity.Name;
                DataRow userRow = DbHelper.GetUserByEmail(authEmail);
                if (userRow == null)
                {
                    DbHelper.CreateUser(authEmail, fullName, phone, Guid.NewGuid().ToString("N").Substring(0, 10) + "A@1", "Customer");
                    userRow = DbHelper.GetUserByEmail(authEmail);
                }

                if (userRow != null)
                {
                    int    userId    = (int)userRow["UserId"];
                    string machineId = Session["BookingMachineId"] as string ?? "CAT-320";
                    int    days      = ParseDays(BookingDuration);
                    int    rentVal   = ParseAmount(RentalFee);
                    int    delVal    = ParseAmount(DeliveryFee);
                    int    taxVal    = ParseAmount(Taxes);
                    int    totVal    = ParseAmount(TotalAmount);

                    string bkgId = DbHelper.CreateBooking(
                        userId, machineId, MachineName,
                        DateTime.Today.AddDays(1), DateTime.Today.AddDays(1 + Math.Max(1, days - 1)), days,
                        BookingDates, rentVal, delVal, taxVal, totVal,
                        fullName, email, phone, street, city, state, pin, landmark, project,
                        city + ", " + state, MachineImage);

                    Session["BookingId"] = bkgId;
                }
            }
            catch { }

            Response.Redirect("Payment.aspx");
        }

        private void ShowError(string msg)
        {
            pnlError.Visible = true;
            lblError.Text    = msg;
        }

        private static int ParseAmount(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return 0;
            s = s.Replace(",", "").Replace("₹", "").Trim();
            int v;
            return int.TryParse(s, out v) ? v : 0;
        }

        private static int ParseDays(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return 5;
            var m = Regex.Match(s, @"\d+");
            return m.Success ? int.Parse(m.Value) : 5;
        }

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            try
            {
                var regex = new Regex(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");
                if (!regex.IsMatch(email)) return false;
                return new System.Net.Mail.MailAddress(email).Address == email;
            }
            catch { return false; }
        }
    }
}
