using ICD_import_razorPages_core.Services;
using Main1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ICD_import_razorPages_core
{
    public interface IObjectDataFactory
    {
        void SetObject(ObjectData obj);
        void setBaseProperties(int? categoryId, int? sourceId);
        void setDictionaryValue(List<DictionaryMap> maps);
        bool isCorrect();
        string GetObjectDataKey(int[] headerIds);
        void Fill();
        void Update();

        void AddPhoto(int fieldId, string[] names);
        ObjectData GetObject();

        bool hasPhotos();
        bool ifWasUpdated();
    }
}
