using ICD_import_razorPages_core.Services;
using System.Collections.Generic;
using System.Data;

namespace ICD_import_razorPages_core
{

    public class ObjectDataFactory : ObjectDataFactoryAbstract, IObjectDataFactory
    {
        public ObjectDataFactory(DataRow row, int objectTitleHeaderId, List<Map> fieldMaps, Dictionary<string, string> headerTitleIds)
            :base(row, objectTitleHeaderId, fieldMaps, headerTitleIds)
        { }
    }       
}
