using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using ICD_import_razorPages_core.Services;
using Main1;

namespace ICD_import_razorPages_core.Import
{
    public class CheckDuplicateWithBirthDate: ICheckDuplicate
    {
        private int _fieldBirthDateId;
        private List<forDuplicateWithBirthDate> _fileObjectDataKeys;
        private readonly SSP_DB_SOIContext _context;
        public CheckDuplicateWithBirthDate(List<DataRow> rows, int titleHeaderId, int birthDateHeaderId, int fieldBirthDateId)
        {
            _fieldBirthDateId = fieldBirthDateId;
            _context = new SSP_DB_SOIContext();
            var list = new List<forDuplicateWithBirthDate>();

            for (int i = 0; i < rows.Count; i++)
            {
                list.Add(new forDuplicateWithBirthDate() { Title = rows[i][titleHeaderId].ToString().ToPersonTitle().ToLower(), BirthDate = StringToDate(rows[i][birthDateHeaderId].ToString()), RowNumber = i });
            }
            _fileObjectDataKeys = list;
        }

        //public List<KeyObjectData> GetSystemObjectDataKeys()
        //{
        //    var obj = _context.ObjectData.Where(x => x.ObjectTypeId == Configuration.ObjectTypeId).Select(c => new { ObjectDataId = c.ObjectDataId, Title= c.TranslateObjectData.Any(v => v.TranslateData.Culture == "rus") ? c.TranslateObjectData.First(v => v.TranslateData.Culture == "rus").TranslateData.Title : c.Title, BirthDate= DateToString(c.FieldValueDate.FirstOrDefault(b => b.FieldId == _fieldBirthDateId).Value)}).ToList();

        //    return obj.Select(x => new KeyObjectData()
        //    {
        //        Key = String.Concat(x.Title.ToPersonTitle().ToLower(),x.BirthDate),
        //        ObjectDataId = x.ObjectDataId,
        //        Title = x.Title
        //    }).ToList();
        //}

        public List<MapsObjectData> Check()
        {
            var obj = _context.ObjectData.Where(x => x.ObjectTypeId == ImportDataSettings.ObjectTypeId).Select(c => new { ObjectDataId = c.ObjectDataId, Title = c.TranslateObjectData.Any(v => v.TranslateData.Culture == "rus") ? c.TranslateObjectData.First(v => v.TranslateData.Culture == "rus").TranslateData.Title : c.Title, BirthDate = DateToString(c.FieldValueDate.FirstOrDefault(b => b.FieldId == _fieldBirthDateId).Value) }).ToList();

            var keys = obj.Select(x => new KeyObjectData()
            {
                Key = String.Concat(x.Title.ToPersonTitle().ToLower(), x.BirthDate),
                ObjectDataId = x.ObjectDataId,
                Title = x.Title
            }).ToList();
            return _fileObjectDataKeys.Join(keys, c => String.Concat(c.Title, DateToString(c.BirthDate)), b => b.Key, (c, b) => new MapsObjectData() { ObjectDataId = b.ObjectDataId, RowNumber = c.RowNumber, ObjectTitle = b.Title }).ToList();
        }

        private string DateToString(DateTime? date)
        {
            if (date == null)
                return "";
            
            return date < (new DateTime(1799, 1,1)) ? "": date.Value.ToString("d", CultureInfo.CreateSpecificCulture("de-DE"));
        }

        private DateTime? StringToDate(string str)
        {
            return DateTime.TryParse(str, out DateTime date) ? date : (DateTime?)null;
        }
    }


    public class forDuplicateWithBirthDate
    {
        public string Title;
        public DateTime? BirthDate;
        public int RowNumber;
    }
}
