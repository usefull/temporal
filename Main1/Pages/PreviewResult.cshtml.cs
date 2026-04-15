using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using ICD_import_razorPages_core.Import;
using ICD_import_razorPages_core.Services;
using Main1;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ICD_import_razorPages_core.Pages
{
    public class PreviewResultModel : PageModel
    {
        public List<ObjectData> toCreateObjectData;

        public List<MapsObjectData> DuplicateObjectData;

        public List<MapsObjectData> UpdatedDuplicateObjectData;

        public List<ObjectData> CreatedObjectData;

        public List<string> AddedPhotos;

        public string Host = Configuration.Host;

        public bool IsCorrect;

        [BindProperty]
        public string ff { get; set; }

        bool isCorrect;

        public PreviewResultModel()
        {
            CreatedObjectData = new List<ObjectData>();
            UpdatedDuplicateObjectData = new List<MapsObjectData>();
            toCreateObjectData = new List<ObjectData>();
            DuplicateObjectData = new List<MapsObjectData>();
            AddedPhotos = new List<string>();
        }

        public void OnGet()
        {
            IsCorrect = true;
            if (ImportDataSettings.Duplicates == null && ImportDataSettings.ToCreate ==null)
            {
                IsCorrect = false;
                return;
            }
            DuplicateObjectData = ImportDataSettings.Duplicates;
            toCreateObjectData = ImportDataSettings.ToCreate;
        }

        public void OnPost(int age)
        {
            IsCorrect = true;
            DuplicateObjectData = ImportDataSettings.Duplicates;
            toCreateObjectData = ImportDataSettings.ToCreate;
            var sspContext = new SSP_DB_SOIContext();

            var dtService = ImportDataSettings.dtService;

            IObjectDataHandler objectHandler;
            if (ImportDataSettings.ifWithPhoto && ImportDataSettings.PhotoFieldId.HasValue)
            {
                if (ImportDataSettings.BirthDateHeaderId.HasValue)
                    objectHandler = new ObjectDataWithPhotoHandler(ImportDataSettings.PhotosPath, ImportDataSettings.PhotoFieldId.Value, ImportDataSettings.ObjectTitleHeader, ImportDataSettings.BirthDateHeaderId.Value);
                else
                    objectHandler = new ObjectDataWithPhotoHandler(ImportDataSettings.PhotosPath, ImportDataSettings.PhotoFieldId.Value, ImportDataSettings.ObjectTitleHeader);
            }
            else
                objectHandler = new ObjectDataWithoutPhotoHandler();

            var duplicates = new List<MapsObjectData>();
            CreatedObjectData = new List<ObjectData>();
            AddedPhotos = new List<string>();
            var headers = dtService.GetHeaders();
            var engHeaders = ImportDataSettings.dtEngService == null? new Dictionary<string, string>() :ImportDataSettings.dtEngService.GetHeaders();


            //for (int i = 1; i < dtService.RowCount(); i++)
            //Parallel.ForEach(dtService.GetRowsWithoutHeader(), new ParallelOptions { MaxDegreeOfParallelism = 5 }, row =>
            //{
            //    var _ssp = new SSP_DB_SOIContext();
            //    var row = dtService.getRow(i);
            //    var factory = new ObjectDataFactory(row, ImportDataSettings.ObjectTitleHeader, toMap, headers);
            //    if (ImportDataSettings.Duplicates.Select(v => v.RowNumber).Contains(dtService.IndexOf(row)))
            //    {
            //        var dupl = ImportDataSettings.Duplicates.FirstOrDefault(v => v.RowNumber == dtService.IndexOf(row));
            //        var obj = _ssp.ObjectData.Find(dupl.ObjectDataId);
            //        factory.SetObject(obj);
            //        if (!factory.isCorrect())
            //            return;
            //        factory.setBaseProperties(ImportDataSettings.CategoryId, ImportDataSettings.SourceId);
            //        factory.Update();
            //        if (factory.ifUpdated)
            //            duplicates.Add(dupl);
            //        AddedPhotos.AddRange(objectHandler.AddPhoto(factory));
            //    }
            //    else
            //    {
            //        if (!factory.isCorrect())
            //            return;
            //        factory.Fill();
            //        factory.setBaseProperties(ImportDataSettings.CategoryId, ImportDataSettings.SourceId);
            //        AddedPhotos.AddRange(objectHandler.AddPhoto(factory));
            //        var obj = factory.GetObject();
            //        _ssp.ObjectData.Add(obj);
            //        CreatedObjectData.Add(obj);
            //    }
            //    try
            //    {
            //        _ssp.SaveChanges();
            //    }
            //    catch (Exception e)
            //    {

            //    }

            //});

            var rows = dtService.GetRowsWithoutHeader().ToList();
            var engRows = ImportDataSettings.dtEngService == null ? new List<DataRow>() : ImportDataSettings.dtEngService.GetRowsWithoutHeader();

            ;

            IObjectDataFactory factory;
           
            rows.ForEach(row =>
            {
                Debug.WriteLine($"{row[0]}");
                var _ssp = new SSP_DB_SOIContext();
                var ind = rows.IndexOf(row);
                //var row = dtService.getRow(i);
                if (ImportDataSettings.dtEngService == null)
                    factory = new ObjectDataFactory(row, ImportDataSettings.ObjectTitleHeader, ImportDataSettings.Maps.ToList(), headers);
                else
                    factory = new ObjectDataFactoryWithEng(row, engRows[ind], ImportDataSettings.ObjectTitleHeader, ImportDataSettings.Maps.ToList(), headers, engHeaders);

                var dupl = ImportDataSettings.Duplicates.FirstOrDefault(v => v.RowNumber == ind);
                if (dupl !=null)
                {
                    var obj = _ssp.ObjectData.Find(dupl.ObjectDataId);
                    factory.SetObject(obj);
                    if (!factory.isCorrect())
                        return;
                    factory.setBaseProperties(ImportDataSettings.DictionaryItemId, ImportDataSettings.SourceId);
                    factory.Update();
                    factory.setDictionaryValue(ImportDataSettings.DictionaryMaps.ToList());
                    if (factory.ifWasUpdated())
                        duplicates.Add(dupl);
                    AddedPhotos.AddRange(objectHandler.AddPhoto(factory));
                }
                else
                {
                    // закоментируй, для предотвращения создания новых объектов.
                    if (!factory.isCorrect())
                        return;
                    factory.Fill();
                    factory.setBaseProperties(ImportDataSettings.DictionaryItemId, ImportDataSettings.SourceId);
                    factory.setDictionaryValue(ImportDataSettings.DictionaryMaps.ToList());
                    AddedPhotos.AddRange(objectHandler.AddPhoto(factory));
                    var obj = factory.GetObject();
                    _ssp.ObjectData.Add(obj);
                    CreatedObjectData.Add(obj);
                }
                try
                {
                    _ssp.SaveChanges();
                }
                catch (Exception e)
                {
                    ;
                }

            });

            if (ImportDataSettings.ifWithPhoto && Directory.Exists(ImportDataSettings.PhotosPath))
            {
                var path = Path.Combine(ImportDataSettings.PhotosPath, "toCopy");
                Directory.CreateDirectory(path);
                foreach (var photo in AddedPhotos)
                {
                    if(System.IO.File.Exists(Path.Combine(ImportDataSettings.PhotosPath, photo)) && !System.IO.File.Exists(Path.Combine(path, photo)))
                        System.IO.File.Copy(Path.Combine(ImportDataSettings.PhotosPath, photo), Path.Combine(path, photo));
                }
            }

            UpdatedDuplicateObjectData = duplicates;


        }



    }
}