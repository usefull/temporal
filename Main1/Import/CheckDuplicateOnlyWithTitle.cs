using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using ICD_import_razorPages_core.Services;
using Main1;

namespace ICD_import_razorPages_core.Import
{
    public class CheckDuplicateOnlyWithTitle : ICheckDuplicate
    {
        private List<forDuplicateWithOnlyTitle> _fileObjectDataKeys;
        private readonly SSP_DB_SOIContext _context;
        public CheckDuplicateOnlyWithTitle(List<DataRow> rows, int headerId)
        {
            _context = new SSP_DB_SOIContext();
            _fileObjectDataKeys = new List<forDuplicateWithOnlyTitle>();
            foreach (var row in rows)
            {
                _fileObjectDataKeys.Add(new forDuplicateWithOnlyTitle() { Title = row[headerId].ToString().ToPersonTitle().ToLower(), RowNumber = rows.IndexOf(row) });
            }
        }

        public List<KeyObjectData> GetSystemObjectDataKeys()
        {
            var obj =  _context.ObjectData.Where(x => x.ObjectTypeId == ImportDataSettings.ObjectTypeId).Select(c => new { ObjectDataId = c.ObjectDataId, Title = c.TranslateObjectData.Any(v => v.TranslateData.Culture == "rus") ? c.TranslateObjectData.First(v => v.TranslateData.Culture == "rus").TranslateData.Title : c.Title}).ToList();

            return obj.Select(c => new KeyObjectData() { Key = c.Title.ToPersonTitle().ToLower(), ObjectDataId = c.ObjectDataId, Title = c.Title }).ToList();
        }

        public List<MapsObjectData> Check()
        {

            var obj = _context.ObjectData.Where(x => x.ObjectTypeId == ImportDataSettings.ObjectTypeId).Select(c => new { ObjectDataId = c.ObjectDataId, Title = c.TranslateObjectData.Any(v => v.TranslateData.Culture == "rus") ? c.TranslateObjectData.First(v => v.TranslateData.Culture == "rus").TranslateData.Title : c.Title }).ToList();

            var keys =  obj.Select(c => new KeyObjectData() { Key = c.Title.ToPersonTitle().ToLower(), ObjectDataId = c.ObjectDataId, Title = c.Title }).ToList();
            return _fileObjectDataKeys.Join(keys, c => c.Title, b => b.Key, (c, b) => new MapsObjectData() { ObjectDataId = b.ObjectDataId, RowNumber = c.RowNumber, ObjectTitle = b.Title }).ToList();
        }
    }

    public class forDuplicateWithOnlyTitle
    {
        public string Title;
        public int RowNumber;
    }
}
