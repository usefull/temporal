using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ICD_import_razorPages_core.Services;
using Main1;

namespace ICD_import_razorPages_core.Import
{
    interface ICheckDuplicate
    {
        //List<KeyObjectData> GetSystemObjectDataKeys();
        List<MapsObjectData> Check();
    }

    public class KeyObjectData
    {
        public int ObjectDataId;
        public string Key;
        public string Title;

    }

    public class MapsObjectData 
    {
        public int ObjectDataId;
        public int RowNumber;
        public string ObjectTitle;

    }
}
