using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ICD_import_razorPages_core.Services;
using Main1;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ICD_import_razorPages_core.Pages
{
    public class importModel : PageModel
    {
        private IHostingEnvironment _environment;
        public importModel(IHostingEnvironment environment)
        {
            _environment = environment;
        }

        [BindProperty]
        [Display(Name = "Файл с основным списком")]
        public IFormFile Upload { get; set; }

        [BindProperty]
        [Display(Name = "Файл с переводами")]
        public IFormFile UploadEng { get; set; }

        [BindProperty]
        [Display(Name = "Путь к фотографиям")]
        public string PhotosPath { get; set; }

        [BindProperty]
        [Display(Name = "Тип объектов")]
        public int ObjectTypeId { get; set; }

        [BindProperty]
        [Display(Name = "Источник")]
        public int? SourceId { get; set; }

        [BindProperty]
        [Display(Name = "Поле со словарным значением")]
        public int? FieldForDictionaryId { get; set; }

        [BindProperty]
        [Display(Name = "Значение словарного поля")]
        public int? DictionaryItemId{ get; set; }

        public List<SelectListItem> ObjectTypeList { get; set; }
        public List<SelectListItem> SourceList { get; set; }

        public JsonResult OnGetDictionaryFields(int id)
        {       
            var fields = (new SSP_DB_SOIContext()).Field.Where(c => c.FieldGroup.ObjectTypeId == id && c.FieldType.ClassName == "SSP_Dictionary").Select(c=> new SelectListItem{ Value = c.FieldId.ToString(), Text = c.TranslateField.Any(x => x.TranslateConstructor.Culture == "rus") ? c.TranslateField.First(v => v.TranslateConstructor.Culture == "rus").TranslateConstructor.Title : c.Title }).ToList(); 
            return new JsonResult(fields);
        }

        public JsonResult OnGetDictionaryItems(int id)
        {
            var context = new SSP_DB_SOIContext();
            var field = context.Field.FirstOrDefault(c => c.FieldId == id);
            if (field != null && field.DictionaryId.HasValue)
            {
                var items = (new SSP_DB_SOIContext()).DictionaryItem.Where(c => c.DictionaryId == field.DictionaryId).ToList().Select(c => new SelectListItem() { Value = c.DictionaryItemId.ToString(), Text = c.TranslateDictionaryItem.Any(x => x.TranslateConstructor.Culture == "rus") ? c.TranslateDictionaryItem.First(x => x.TranslateConstructor.Culture == "rus").TranslateConstructor.Title : c.Title }).ToList();
                return new JsonResult(items);
            }
            return new JsonResult(new List<SelectListItem>());
        }

        public ActionResult OnGetSettingsReset()
        {
            ImportDataSettings.Reset();
            CacheManager.DeleteAll();
            return RedirectToPage("Import"); 
        }

        public void OnGet()
        {
            if (!CacheManager.Exists("objecttypes"))
            {
                ObjectTypeList = (new SSP_DB_SOIContext()).ObjectType.Select(c => new SelectListItem() { Value = c.ObjectTypeId.ToString(), Text = c.TranslateObjectType.Any(x => x.TranslateConstructor.Culture == "rus") ? c.TranslateObjectType.First(x => x.TranslateConstructor.Culture == "rus").TranslateConstructor.Title : c.Title }).ToList();

                CacheManager.Write<List<SelectListItem>>("objecttypes", ObjectTypeList);
            }
            ObjectTypeList = CacheManager.Get<List<SelectListItem>>("objecttypes");

            if (!CacheManager.Exists("sources"))
            {
                SourceList =
                    (new SSP_DB_SOIContext()).ObjectDataSource.ToList().Select(c => new SelectListItem() { Value = c.ObjectDataSourceId.ToString(), Text = c.TranslateSource.Any(x => x.TranslateConstructor.Culture == "rus") ? c.TranslateSource.First(x => x.TranslateConstructor.Culture == "rus").TranslateConstructor.Title : c.Title }).ToList();
                CacheManager.Write<List<SelectListItem>>("sources", SourceList);
            }
            SourceList = CacheManager.Get<List<SelectListItem>>("sources");
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Upload == null)
                return RedirectToPage("Import");

            var file = Path.Combine(_environment.ContentRootPath, "UploadFiles", Upload.FileName);
            
            if(Path.GetExtension(file) != ".xlsx")
                return RedirectToPage("Import");

            using (var fileStream = new FileStream(file, FileMode.Create))
            {
                await Upload.CopyToAsync(fileStream);
            }

            IFileReader reader = new ExcelReader(file);
            var dt = reader.read();

            if (UploadEng != null)
            {
                var fileeng = Path.Combine(_environment.ContentRootPath, "UploadFiles", UploadEng.FileName);
                if (Path.GetExtension(fileeng) == ".xlsx")
                {
                    using (var fileStream = new FileStream(fileeng, FileMode.Create))
                    {
                        await UploadEng.CopyToAsync(fileStream);
                    }
                    IFileReader engReader = new ExcelReader(fileeng);
                    var dte = engReader.read();
                    ImportDataSettings.dtEngService = new DataTableService(dte, Path.GetFileName(fileeng));

                }
            }
            else
                ImportDataSettings.dtEngService = null;

            ImportDataSettings.dtService = new DataTableService(dt, Path.GetFileName(file));

            ImportDataSettings.ifWithPhoto = false;
            ImportDataSettings.Duplicates = new List<Import.MapsObjectData>();
            ImportDataSettings.ToCreate = new List<ObjectData>();
            if (!String.IsNullOrEmpty(PhotosPath) && Directory.Exists(PhotosPath))
                ImportDataSettings.ifWithPhoto = true;
            ImportDataSettings.PhotosPath = PhotosPath;
            ImportDataSettings.FilePath = Path.GetFileName(file);
            ImportDataSettings.DictionaryItemId = DictionaryItemId;
            ImportDataSettings.SourceId = SourceId;
            ImportDataSettings.ObjectTypeId = ObjectTypeId;
            ImportDataSettings.FieldForDictionaryId = FieldForDictionaryId;
            CacheManager.DeleteAll();

            return RedirectToPage("Map");
        }


    }
}