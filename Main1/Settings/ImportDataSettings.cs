using ICD_import_razorPages_core.Import;
using Main1;
using System.Collections.Generic;

namespace ICD_import_razorPages_core.Services
{
    public static class ImportDataSettings
    {
        public static DataTableService dtService { get; set; }

        public static DataTableService dtEngService { get; set; }

        public static Map[] Maps { get; set; }

        public static DictionaryMap[] DictionaryMaps { get; set; }

        public static List<MapsObjectData> Duplicates { get; set; }

        public static List<ObjectData> ToCreate { get; set; }

        public static bool ifWithPhoto = false;
        public static string PhotosPath { get; set; }

        public static int ObjectTitleHeader { get; set; }
        public static int? PhotoFieldId { get; set; }
        public static int? BirthDateHeaderId { get; set; }

        public static int? SourceId { get; set; }

        public static int? DictionaryItemId { get; set; }

        public static int? FieldForDictionaryId { get; set; }

        public static int ObjectTypeId { get; set; }

        public static string FilePath { get; set; }

        public static void Reset()
        {
            dtEngService = null;
            dtService = null;
            Maps = null;
            DictionaryMaps = null;
            Duplicates = new List<MapsObjectData>();
            ToCreate = new List<ObjectData>();
            PhotosPath = "";
            ObjectTitleHeader = 0;
            PhotoFieldId = null;
            BirthDateHeaderId = null;
            SourceId = null;
            DictionaryItemId = null;
            FieldForDictionaryId = null;
            ObjectTypeId = 0;
            FilePath = null;
        }

    }


    public class Map
    {
        public int FieldId { get; set; }
        public string FieldTitle { get; set; }
        public string[] HeaderIds { get; set; }
    }

    public class DictionaryMap
    {
        public int FieldId { get; set; }
        public string FieldTitle { get; set; }
        public string HeaderId { get; set; }
        public int DictionaryId { get; set; }
    }


}
