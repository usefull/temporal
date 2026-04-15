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
using Microsoft.AspNetCore.Http;

namespace ICD_import_razorPages_core.Pages
{
    public class checkDuplicatesModel : PageModel
    {
        public bool IsCorrect;

        public List<ObjectData> toCreate;

        public List<MapsObjectData> Duplicates;

        [BindProperty]
        [Display(Name = "Заголовок списка с названием ИО")]
        public int ObjectTitleHeader { get; set; }

        [BindProperty]
        [Display(Name = "Поле даты рождения")]
        public int? BirthDateFieldId { get; set; }

        [BindProperty]
        [Display(Name = "Заголовок списка с датой рождения")]
        public int? BirthDateHeaderId { get; set; }

        public List<SelectListItem> Headers;

        public List<SelectListItem> Fields;

        public string Host;

        public checkDuplicatesModel()
        {
            IsCorrect = false;
            Host = Configuration.Host;
            toCreate = new List<ObjectData>();
            Duplicates = new List<MapsObjectData>();
        }

        public void OnGet()
        {
            if (ImportDataSettings.dtService == null)
            {
                IsCorrect = false;
                return;
            }
            IsCorrect = true;
            PrepareModel(ImportDataSettings.dtService);
        }


        public void OnPost()
        {
            IsCorrect = true;
            ICheckDuplicate service;
            var dtService = ImportDataSettings.dtService;
            PrepareModel(dtService);
            var rows = dtService.GetRowsWithoutHeader();
            //Поиск потенциальных дубликатов по названию ИО
            if (BirthDateHeaderId.HasValue && BirthDateFieldId.HasValue)
                service = new CheckDuplicateWithBirthDate(rows, ObjectTitleHeader, BirthDateHeaderId.Value, BirthDateFieldId.Value);
            else
                service = new CheckDuplicateOnlyWithTitle(rows, ObjectTitleHeader);

            var dupl = service.Check();
            Duplicates = dupl.ToList();

            foreach (var r in rows)
            {
                var ind = rows.IndexOf(r);
                if (dupl.Select(v => v.RowNumber).Contains(ind))
                    continue;
                var obj = new ObjectData();
                obj.Title = r[ObjectTitleHeader].ToString().ToPersonTitle();
                if (String.IsNullOrWhiteSpace(obj.Title))
                    continue;

                toCreate.Add(obj);
            }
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
            
            Fields = f.Select(c => new SelectListItem() { Value = c.FieldId.ToString(), Text = c.TranslateField.Any(x => x.TranslateConstructor.Culture == "rus") ? c.TranslateField.First(v => v.TranslateConstructor.Culture == "rus").TranslateConstructor.Title : c.Title }).ToList();
                          
        }
    }
}