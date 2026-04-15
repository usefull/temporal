using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ICD_import_razorPages_core
{
    public static class ExtenstionMethods
    {
        public static string ToPersonTitle(this String str)
        {
            return str.Split('(')[0].Trim();
        }
    }
}
