using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI;

namespace machinehub
{
    /// <summary>
    /// Equipment Gallery Page:
    /// Displays equipment photos for the selected machine and links back to details or forward to SelectDate.
    /// </summary>
    public partial class Gallery : Page
    {
        public string MachineId       { get; set; } = "CAT-320";
        public string Brand           { get; set; } = "CATERPILLAR";
        public string ModelName       { get; set; } = "320 Hydraulic Excavator";
        public string MachineLocation { get; set; } = "Mumbai";
        public string MachineImage    { get; set; } = "Images/excavator.jpg";
        public bool   IsAvailable     { get; set; } = true;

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
            string mapped;
            string resolvedId = string.IsNullOrEmpty(rawParam)
                ? "CAT-320"
                : (ShorthandMap.TryGetValue(rawParam, out mapped) ? mapped : rawParam);

            DataRow row = null;
            try { row = DbHelper.GetMachineById(resolvedId); } catch { }

            if (row != null)
            {
                MachineId       = row["MachineId"].ToString();
                Brand           = row["Brand"].ToString();
                ModelName       = row["ModelName"].ToString();
                MachineLocation = row["Location"].ToString();
                string img      = row["ImageUrl"].ToString();
                MachineImage    = string.IsNullOrEmpty(img) ? "Images/excavator.jpg" : (img.StartsWith("~/") ? img.Substring(2) : img);
                IsAvailable     = row["IsAvailable"] != DBNull.Value && Convert.ToBoolean(row["IsAvailable"]);
            }
        }
    }
}
