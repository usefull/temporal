using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using ICD_import_razorPages_core.Import;
using ICD_import_razorPages_core.Services;
using Main1;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ICD_import_razorPages_core.Pages
{
    public class MapModel : PageModel
    {
        private SSP_DB_SOIContext _sspContext = new SSP_DB_SOIContext();
        public bool IsCorrect { get; set; } = true;

        [BindProperty]
        [Display(Name = "Обновлять ИО")]
        public bool IfUpdate { get; set; }

        [BindProperty]
        [Display(Name = "Соответствия для простых значений")]
        public Map[] Maps { get; set; }

        [BindProperty]
        [Display(Name = "Соответствия для словарных значений")]
        public DictionaryMap[] DictionaryMaps { get; set; }

        [BindProperty]
        [Display(Name = "Заголовок списка с названием ИО")]
        public int ObjectTitleHeader { get; set; }

        [BindProperty]
        [Display(Name = "Поле даты рождения")]
        public int? BirthDateFieldId { get; set; }

        [BindProperty]
        [Display(Name = "Поле для фотографий")]
        public int? PhotoFieldId { get; set; }

        public List<SelectListItem> Headers;

        public List<SelectListItem> PhotoFields;

        public MapModel()
        {
            Headers = new List<SelectListItem>();
        }

        public void OnGet()
        {

            if (ImportDataSettings.dtService == null)
            {
                IsCorrect = false;
                return;
            }
            PrepareModel(ImportDataSettings.dtService);
        }

        private void PrepareModel(DataTableService ds)
        {
            var _sspContext = new SSP_DB_SOIContext();
            if (!CacheManager.Exists("headers"))
            {
                Headers = ds.GetHeaders().Select(v => new SelectListItem() { Value = v.Key, Text = v.Value }).ToList();
                CacheManager.Write<List<SelectListItem>>("headers", Headers);
            }
            Headers = CacheManager.Get<List<SelectListItem>>("headers");

            var f = new List<Field>();
            if (!CacheManager.Exists("fields"))
            {
                f = _sspContext.Field.Where(c => c.FieldGroup.ObjectTypeId == ImportDataSettings.ObjectTypeId).ToList();

                CacheManager.Write<List<Field>>("fields", f);
            }
            else
             f = CacheManager.Get<List<Field>>("fields");
            Maps = f.Where(c => Configuration.FieldTypes.Contains(c.FieldType.ClassName)).OrderBy(c => c.FieldGroupId).ThenBy(c => c.Weight).ToList().ToDictionary(x => x.FieldId, c => c.TranslateField.Any(x => x.TranslateConstructor.Culture == "rus") ? c.TranslateField.First(v => v.TranslateConstructor.Culture == "rus").TranslateConstructor.Title : c.Title).Select(x => new Map()
            {
                FieldId = x.Key,
                FieldTitle = x.Value
            }).ToArray();

            DictionaryMaps = f.Where(c => c.FieldType.ClassName == "SSP_Dictionary").ToList().Select(c => new DictionaryMap()
            {
                FieldId = c.FieldId,
                FieldTitle = c.TranslateField.Any(x => x.TranslateConstructor.Culture == "rus") ? c.TranslateField.First(v => v.TranslateConstructor.Culture == "rus").TranslateConstructor.Title : c.Title,
                DictionaryId = c.DictionaryId??0
            }).ToArray();

            var d = new Dictionary<int, string>();
            if (!CacheManager.Exists("photofields"))
            {
                var fields = _sspContext.Field.Where(c => c.FieldGroup.ObjectTypeId == ImportDataSettings.ObjectTypeId && c.FieldType.ClassName == "SSP_Image");
                d = fields.ToList().ToDictionary(x => x.FieldId, c => c.TranslateField.Any(x => x.TranslateConstructor.Culture == "rus") ? c.TranslateField.First(v => v.TranslateConstructor.Culture == "rus").TranslateConstructor.Title : c.Title);
                CacheManager.Write<Dictionary<int, string>>("photofields", d);
            }
            else
                d = CacheManager.Get<Dictionary<int, string>>("photofields");
            PhotoFields = d.Select(c=> new SelectListItem() { Value = c.Key.ToString(), Text =c.Value}).ToList();
                 
        }

        public IActionResult OnPost(Map[] map)
        {
            ImportDataSettings.PhotoFieldId = PhotoFieldId;
            ImportDataSettings.ObjectTitleHeader = ObjectTitleHeader;
            ImportDataSettings.Maps = Maps.Where(v => v.HeaderIds != null && v.HeaderIds.Count() > 0).ToArray();
            ImportDataSettings.DictionaryMaps = DictionaryMaps.Where(v => v.HeaderId != null).ToArray();

            ICheckDuplicate service;
            var dtService = ImportDataSettings.dtService;

            //Поиск потенциальных дубликатов по названию ИО
            int? birthDateHeaderId = null;
            var rows = dtService.GetRowsWithoutHeader();
            if (BirthDateFieldId!=null)
                if(Maps.ToList().FirstOrDefault(c => c.FieldId == BirthDateFieldId).HeaderIds != null && Maps.ToList().FirstOrDefault(c => c.FieldId == BirthDateFieldId).HeaderIds.Count() > 0)
                    birthDateHeaderId = Int32.Parse(Maps.ToList().FirstOrDefault(c => c.FieldId == BirthDateFieldId).HeaderIds[0]) ;
            if(birthDateHeaderId.HasValue)
                service = new CheckDuplicateWithBirthDate(rows, ObjectTitleHeader, birthDateHeaderId.Value, BirthDateFieldId.Value);
            else
                service = new CheckDuplicateOnlyWithTitle(rows, ObjectTitleHeader);

            ImportDataSettings.BirthDateHeaderId = birthDateHeaderId;

            var dupl = service.Check();
            ImportDataSettings.Duplicates = dupl.ToList();//.GroupBy(c=>c.ObjectDataId, (c, dup) => new { key = c, dup = dup}).Select(x=> x.dup.ToArray()[0]).ToList().OrderBy(c=> c.ObjectTitle).ToList();

            //var toClean = ImportDataSettings.Duplicates.GroupBy(c => c.ObjectTitle.Split('(')[0].ToLower().Trim()).Where(c => c.Count() == 2);
            //IObjectToObjectFactory fact;

            // Удаление найденых дубликатов в самой системе
            //var updated = new List<int>();
            //foreach (var cl in toClean)
            //{
            //    var first = cl.ToArray()[0];
            //    var second = cl.ToArray()[1];
            //    if (first.ObjectTitle.Contains("("))
            //        fact = new ObjectToObjectFactory(second.ObjectDataId, first.ObjectDataId, true);
            //    else if (second.ObjectTitle.Contains("("))
            //        fact = new ObjectToObjectFactory(first.ObjectDataId, second.ObjectDataId, true);
            //    else
            //        continue;
            //    var f = _sspContext.Field.Find(865);
            //    if(fact.FillOnlyEmptyField(f))
            //        updated.Add(fact.GetUpdated());
            //    fact.DeleteFromObject();
            //}


            var toCreate = new List<ObjectData>();

            var headers = dtService.GetHeaders();
            foreach (var r in rows)
            {
                var ind = rows.IndexOf(r);
                if (ImportDataSettings.Duplicates.Select(v => v.RowNumber).Contains(ind))
                    continue;
                
                var obj = new ObjectData();
                obj.Title = r[ObjectTitleHeader].ToString().Split('(')[0];
                if (String.IsNullOrWhiteSpace(obj.Title))
                    continue;

                toCreate.Add(obj);
            }

            ImportDataSettings.ToCreate = toCreate.OrderBy(c=> c.Title).ToList();
            return RedirectToPage("PreviewResult");
        }

    }
}