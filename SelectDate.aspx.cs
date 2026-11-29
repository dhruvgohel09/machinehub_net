using System;
using System.Data;
using System.Web.UI;

namespace machinehub
{
    /// <summary>
    /// Step 1 of Booking Flow: Select Rental Dates and Times.
    /// Loads machine info from MachineHubDB by query-string parameter,
    /// stores selection in Session, and forwards to Step 2 (BookingForm.aspx).
    /// </summary>
    public partial class SelectDate : Page
    {
        // Public properties exposed to ASPX markup
        public string MachineName    { get; set; } = "CATERPILLAR 320 Hydraulic Excavator";
        public string MachineCategory{ get; set; } = "Excavators";
        public string DailyRateText  { get; set; } = "₹28,000 / day";
        public string MachineImage   { get; set; } = "Images/excavator.jpg";
        public string MachineLocation{ get; set; } = "Mumbai";
        public int    DailyRateVal   { get; set; } = 28000;

        // Track the resolved DB machine ID for session storage
        private string _machineId = "";

        /// <summary>Page Load — loads selected machine from DB.</summary>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string machine = (Request.QueryString["machine"] ?? "").Trim();

                // ✅ Map query-string shorthand to DB MachineId, or use direct MachineId
                string dbMachineId = machine;
                if      (machine.Equals("CAT320", StringComparison.OrdinalIgnoreCase))   dbMachineId = "CAT-320";
                else if (machine.Equals("PC210LC", StringComparison.OrdinalIgnoreCase))  dbMachineId = "KOM-210";
                else if (machine.Equals("JCB220X", StringComparison.OrdinalIgnoreCase))  dbMachineId = "JCB-220";
                else if (machine.Equals("HIT210", StringComparison.OrdinalIgnoreCase))   dbMachineId = "HIT-210";
                else if (machine.Equals("VOL200", StringComparison.OrdinalIgnoreCase))   dbMachineId = "VOL-200";
                else if (machine.Equals("JCB3CX", StringComparison.OrdinalIgnoreCase))   dbMachineId = "JCB-3DX";
                else if (machine.Equals("JCB3DX", StringComparison.OrdinalIgnoreCase))   dbMachineId = "JCB-3DX";
                else if (machine.Equals("CATD6", StringComparison.OrdinalIgnoreCase))    dbMachineId = "CAT-D6";
                else if (machine.Equals("KOMWA380", StringComparison.OrdinalIgnoreCase)) dbMachineId = "KOM-WA380";
                else if (machine.Equals("GENS120", StringComparison.OrdinalIgnoreCase))  dbMachineId = "GEN-S120";
                else if (machine.Equals("JLG660SJ", StringComparison.OrdinalIgnoreCase)) dbMachineId = "JLG-660SJ";
                else if (machine.Equals("GENS326", StringComparison.OrdinalIgnoreCase))  dbMachineId = "GEN-GS326";
                else if (machine.Equals("TOY8FGC", StringComparison.OrdinalIgnoreCase))  dbMachineId = "TOY-8FGC";
                else if (machine.Equals("JCB533", StringComparison.OrdinalIgnoreCase))   dbMachineId = "JCB-533";
                else if (machine.Equals("CAT2ET", StringComparison.OrdinalIgnoreCase))   dbMachineId = "CAT-2ET";
                else if (machine.Equals("CATDE500", StringComparison.OrdinalIgnoreCase)) dbMachineId = "CAT-DE500";
                else if (machine.Equals("KOHKD200", StringComparison.OrdinalIgnoreCase)) dbMachineId = "KOH-KD200";
                else if (machine.Equals("CUMC500", StringComparison.OrdinalIgnoreCase))  dbMachineId = "CUM-C500";

                if (string.IsNullOrEmpty(dbMachineId))
                    dbMachineId = "CAT-320";

                DataRow m = null;
                try { m = DbHelper.GetMachineById(dbMachineId); } catch { }

                if (m == null && dbMachineId != "CAT-320")
                {
                    dbMachineId = "CAT-320";
                    try { m = DbHelper.GetMachineById(dbMachineId); } catch { }
                }

                if (m != null)
                {
                    MachineName     = m["Brand"].ToString() + " " + m["ModelName"].ToString();
                    MachineCategory = m["CategoryName"].ToString();
                    DailyRateVal    = m["DailyRateVal"] != DBNull.Value ? Convert.ToInt32(m["DailyRateVal"]) : 28000;
                    DailyRateText   = "₹" + DailyRateVal.ToString("N0") + " / day";
                    string img      = m["ImageUrl"].ToString();
                    MachineImage    = img.StartsWith("~/") ? img.Substring(2) : img;
                    MachineLocation = m["Location"].ToString();
                    _machineId      = dbMachineId;

                    Session["BookingMachineId"]      = dbMachineId;
                    Session["BookingMachine"]        = MachineName;
                    Session["BookingCategory"]       = MachineCategory;
                    Session["SelectedMachineImage"]  = MachineImage;
                    Session["BookingDailyRateVal"]   = DailyRateVal;
                    Session["BookingDailyRateText"]  = DailyRateText;
                    Session["BookingMachineLocation"]= MachineLocation;
                }
                else
                {
                    _machineId = "CAT-320";
                    Session["BookingMachineId"] = "CAT-320";
                }
            }
            else
            {
                // On postback, restore machine ID and details from session
                _machineId = Session["BookingMachineId"] as string ?? "CAT-320";
                if (Session["BookingMachine"] != null) MachineName = Session["BookingMachine"].ToString();
                if (Session["BookingCategory"] != null) MachineCategory = Session["BookingCategory"].ToString();
                if (Session["SelectedMachineImage"] != null) MachineImage = Session["SelectedMachineImage"].ToString();
                if (Session["BookingDailyRateVal"] != null) DailyRateVal = (int)Session["BookingDailyRateVal"];
                if (Session["BookingDailyRateText"] != null) DailyRateText = Session["BookingDailyRateText"].ToString();
                if (Session["BookingMachineLocation"] != null) MachineLocation = Session["BookingMachineLocation"].ToString();
            }
        }

        /// <summary>
        /// Continue to Step 2 Handler:
        /// Gathers selected dates, calculates fees, stores in Session.
        /// </summary>
        protected void btnContinue_Click(object sender, EventArgs e)
        {
            string dates      = string.IsNullOrEmpty(hdnSelectedDates.Value) ? "Oct 14 - Oct 18, 2026" : hdnSelectedDates.Value;
            string duration   = string.IsNullOrEmpty(hdnDuration.Value)      ? "5 Days"                 : hdnDuration.Value;
            string rentalCost = string.IsNullOrEmpty(hdnRentalCost.Value)    ? "22,500"                 : hdnRentalCost.Value;
            string deliveryFee= string.IsNullOrEmpty(hdnDeliveryFee.Value)   ? "1,200"                  : hdnDeliveryFee.Value;
            string taxes      = string.IsNullOrEmpty(hdnTaxes.Value)         ? "4,266"                  : hdnTaxes.Value;
            string total      = string.IsNullOrEmpty(hdnTotal.Value)         ? "27,966"                 : hdnTotal.Value;

            // Save rental parameters into ASP.NET Session
            Session["BookingDates"]       = dates;
            Session["BookingDuration"]    = duration;
            Session["BookingPickupTime"]  = ddlPickupTime.SelectedValue;
            Session["BookingReturnTime"]  = ddlReturnTime.SelectedValue;
            Session["BookingMachine"]     = MachineName;
            Session["BookingCategory"]    = MachineCategory;
            Session["BookingRentalFee"]   = rentalCost;
            Session["BookingDelivery"]    = deliveryFee;
            Session["BookingTaxes"]       = taxes;
            Session["BookingTotal"]       = total;
            // ✅ Machine ID for DB booking creation in Step 3
            if (!string.IsNullOrEmpty(_machineId))
                Session["BookingMachineId"] = _machineId;

            if (!Request.IsAuthenticated)
            {
                Response.Redirect("Login.aspx?ReturnUrl=" + Server.UrlEncode("BookingForm.aspx"), false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            Response.Redirect("BookingForm.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
