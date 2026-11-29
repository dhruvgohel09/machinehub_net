using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI;

namespace machinehub
{
    /// <summary>
    /// Equipment Detail Page:
    /// Shows full specifications, highlights, pricing estimates, and availability
    /// for a selected machine BEFORE proceeding to SelectDate.aspx.
    /// </summary>
    public partial class EquipmentDetail : Page
    {
        public string MachineId            { get; set; } = "CAT-320";
        public string Brand                { get; set; } = "CATERPILLAR";
        public string ModelName            { get; set; } = "320 Hydraulic Excavator";
        public string MachineCategory      { get; set; } = "Excavators";
        public string MachineWeight        { get; set; } = "22,500 kg";
        public string MachinePower         { get; set; } = "172 HP";
        public string MachineLocation      { get; set; } = "Mumbai";
        public string MachineStatus        { get; set; } = "Available";
        public string BadgeClass           { get; set; } = "available";
        public string MachineImage         { get; set; } = "Images/excavator.jpg";
        public string EquipmentDescription { get; set; } = "";
        public int    DailyRateVal         { get; set; } = 28000;
        public string FormattedDailyRate   { get; set; } = "₹28,000";
        public string Est1Day              { get; set; } = "₹28,000";
        public string Est3Days             { get; set; } = "₹84,000";
        public string Est7Days             { get; set; } = "₹1,96,000";
        public bool   IsAvailable          { get; set; } = true;

        private static readonly Dictionary<string, string> ShorthandMap =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "CAT320",   "CAT-320"   },
            { "PC210LC",  "KOM-210"   },
            { "JCB220X",  "JCB-220"   },
            { "HIT210",   "HIT-210"   },
            { "VOL200",   "VOL-200"   },
            { "JCB3CX",   "JCB-3DX"   },
            { "JCB3DX",   "JCB-3DX"   },
            { "CATD6",    "CAT-D6"    },
            { "KOMWA380", "KOM-WA380" },
            { "GENS120",  "GEN-S120"  },
            { "JLG660SJ", "JLG-660SJ" },
            { "GENS326",  "GEN-GS326" },
            { "TOY8FGC",  "TOY-8FGC"  },
            { "JCB533",   "JCB-533"   },
            { "CAT2ET",   "CAT-2ET"   },
            { "CATDE500", "CAT-DE500" },
            { "KOHKD200", "KOH-KD200" },
            { "CUMC500",  "CUM-C500"  }
        };

        protected void Page_Load(object sender, EventArgs e)
        {
            string rawParam = (Request.QueryString["machine"] ?? Request.QueryString["id"] ?? "").Trim();
            string resolvedId = ResolveMachineId(rawParam);

            DataRow row = null;
            try
            {
                row = DbHelper.GetMachineById(resolvedId);
            }
            catch { }

            if (row != null)
            {
                MachineId       = row["MachineId"].ToString();
                Brand           = row["Brand"].ToString();
                ModelName       = row["ModelName"].ToString();
                MachineCategory = row["CategoryName"].ToString();
                MachineWeight   = row["Weight"].ToString();
                MachinePower    = row["Power"].ToString();
                MachineLocation = row["Location"].ToString();
                MachineStatus   = row["Status"].ToString();
                BadgeClass      = row["BadgeClass"].ToString();
                MachineImage    = ResolveImage(row["ImageUrl"].ToString());
                IsAvailable     = row["IsAvailable"] != DBNull.Value && Convert.ToBoolean(row["IsAvailable"]);
                DailyRateVal    = row["DailyRateVal"] != DBNull.Value ? Convert.ToInt32(row["DailyRateVal"]) : 28000;
            }
            else
            {
                // Fallback for default CAT-320 if DB lookup fails
                MachineId       = string.IsNullOrEmpty(resolvedId) ? "CAT-320" : resolvedId;
                Brand           = "CATERPILLAR";
                ModelName       = "320 Hydraulic Excavator";
                MachineCategory = "Excavators";
                MachineWeight   = "22,500 kg";
                MachinePower    = "172 HP";
                MachineLocation = "Mumbai Depot";
                MachineStatus   = "Available";
                BadgeClass      = "available";
                MachineImage    = "Images/excavator.jpg";
                IsAvailable     = true;
                DailyRateVal    = 28000;
            }

            EquipmentDescription = BuildDescription(Brand, ModelName, MachineCategory, MachineWeight, MachinePower);
            FormattedDailyRate   = "₹" + DailyRateVal.ToString("N0");
            Est1Day              = "₹" + DailyRateVal.ToString("N0");
            Est3Days             = "₹" + (DailyRateVal * 3).ToString("N0");
            Est7Days             = "₹" + (DailyRateVal * 7).ToString("N0");
        }

        private static string ResolveMachineId(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return "CAT-320";
            string mapped;
            if (ShorthandMap.TryGetValue(raw, out mapped))
                return mapped;
            return raw;
        }

        private static string ResolveImage(string img)
        {
            if (string.IsNullOrEmpty(img)) return "Images/excavator.jpg";
            if (img.StartsWith("~/")) return img.Substring(2);
            return img;
        }

        private static string BuildDescription(string brand, string model, string category, string weight, string power)
        {
            return string.Format(
                "The {0} {1} is a high-performance {2} machine engineered for demanding industrial and infrastructure projects. " +
                "With an operating weight of {3} and {4} output, it delivers reliable fuel efficiency, operator comfort, " +
                "and consistent site productivity under continuous heavy-duty operation.",
                brand, model, category.ToLower(), weight, power);
        }
    }
}
