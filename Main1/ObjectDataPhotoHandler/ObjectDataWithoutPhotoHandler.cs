using Main1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ICD_import_razorPages_core
{ 
    public class ObjectDataWithoutPhotoHandler: IObjectDataHandler
    {

        public string[] AddPhoto(IObjectDataFactory factory)
        {
            return new string[] { };
        }

    }
}
