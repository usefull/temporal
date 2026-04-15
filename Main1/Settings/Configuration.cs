using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ICD_import_razorPages_core.Services
{
    public static class Configuration
    {
        public static List<string> FieldTypes = new List<string>()
        {"SSP_String", "SSP_FormattedText", "SSP_Text", "SSP_Date"};

        public static string Host;

        public static int UserId;
        public static int StatusId;
    }
}
