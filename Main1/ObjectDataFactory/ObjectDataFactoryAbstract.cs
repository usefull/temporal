using ICD_import_razorPages_core.Services;
using Main1;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace ICD_import_razorPages_core
{
    public abstract class ObjectDataFactoryAbstract
    {
        internal ObjectData _baseObject;

        internal DataRow _row;

        internal List<Map> _fieldMaps;

        internal int _objectTitleHeaderId;

        internal SSP_DB_SOIContext _sspContext;

        internal Dictionary<string, string> _headerTitles;

        internal bool ifUpdated { get; set; }

        public bool ifWasUpdated()
        {
            return ifUpdated;
        }

        public ObjectDataFactoryAbstract(DataRow row, int objectTitleHeaderId, List<Map> fieldMaps, Dictionary<string, string> headerTitleIds)
        {
            _baseObject = new ObjectData();
            _row = row;
            _fieldMaps = fieldMaps;
            _objectTitleHeaderId = objectTitleHeaderId;
            _sspContext = new SSP_DB_SOIContext();
            _headerTitles = headerTitleIds;
            ifUpdated = false;
        }

        public void SetObject(ObjectData obj)
        {
            _baseObject = obj;
        }

        public void setBaseProperties(int? categoryId, int? sourceId)
        {
            if (sourceId.HasValue && _baseObject.ObjectDataSourceId == null)
            {
                _baseObject.ObjectDataSourceId = sourceId.Value;
                ifUpdated = true;
            }
            if (ImportDataSettings.FieldForDictionaryId.HasValue && ImportDataSettings.FieldForDictionaryId.Value > 1 && categoryId.HasValue && !_baseObject.FieldValueDictionary.Any(c => c.FieldId == ImportDataSettings.FieldForDictionaryId))
            {
                _baseObject.FieldValueDictionary.Add(new FieldValueDictionary() { FieldId = ImportDataSettings.FieldForDictionaryId.Value, Value = categoryId.Value });
                ifUpdated = true;
            }
        }

        public bool isCorrect()
        {
            return !String.IsNullOrWhiteSpace(_row[_objectTitleHeaderId].ToString()) || !String.IsNullOrWhiteSpace(_baseObject.Title);
        }

        public string GetObjectDataKey(int[] headerIds)
        {
            return String.Join("", headerIds.Select(c => _row[c].ToString())).Replace(" ", "");
        }

        public virtual void Fill()
        {
            _baseObject.Title = _row[_objectTitleHeaderId].ToString().ToPersonTitle();
            _baseObject.ObjectTypeId = ImportDataSettings.ObjectTypeId;
            _baseObject.UserId = Configuration.UserId;
            _baseObject.Created = DateTime.Now;
            _baseObject.Updated = DateTime.Now;
            _baseObject.StatusId = Configuration.StatusId;

            _sspContext.Field.Where(x => _fieldMaps.Select(c => c.FieldId).Contains(x.FieldId)).ToList().GroupBy(p => p.FieldType, (key, groups) => new { FieldType = key, Fields = groups.ToList() }).ToList().ForEach(c =>
            {
                FillFields(c.FieldType.ClassName, c.Fields);
            });
        }


        public async Task<int> FillForUpdateWithSaveAsync(int objectDataId)
        {
            var sspContext = new SSP_DB_SOIContext();
            var obj = sspContext.ObjectData.Find(objectDataId);
            this.SetObject(obj);
            if (!this.isCorrect())
                return 0;
            this.setBaseProperties(ImportDataSettings.DictionaryItemId, ImportDataSettings.SourceId);
            int i = await UpdateAsync();

            return i;
        }

        public async Task<ObjectData> FillForCreateWithSaveAsync()
        {
            if (!this.isCorrect())
                return null;

            this.setBaseProperties(ImportDataSettings.DictionaryItemId, ImportDataSettings.SourceId);
            var t = await this.FillAsync();
            return t;
        }


        public virtual void Update()
        {

            _baseObject.Updated = DateTime.Now;

            _sspContext.Field.Where(x => _fieldMaps.Select(c => c.FieldId).Contains(x.FieldId)).ToList().GroupBy(p => p.FieldType, (key, groups) => new { FieldType = key, Fields = groups.ToList() }).ToList().ForEach(c =>
            {
                FillOnlyEmptyFields(c.FieldType.ClassName, c.Fields);
            });
        }

        public async Task<int> UpdateAsync()
        {
            _baseObject.Updated = DateTime.Now;

            _sspContext.Field.Where(x => _fieldMaps.Select(c => c.FieldId).Contains(x.FieldId)).ToList().GroupBy(p => p.FieldType, (key, groups) => new { FieldType = key, Fields = groups.ToList() }).ToList().ForEach(c =>
            {
                FillOnlyEmptyFields(c.FieldType.ClassName, c.Fields);
            });

            int i = await _sspContext.SaveChangesAsync();
            return i;
        }

        public async Task<ObjectData> FillAsync()
        {
            _baseObject.Title = _row[_objectTitleHeaderId].ToString().ToPersonTitle();
            _baseObject.ObjectTypeId = ImportDataSettings.ObjectTypeId;
            _baseObject.UserId = Configuration.UserId;
            _baseObject.Created = DateTime.Now;
            _baseObject.Updated = DateTime.Now;
            _baseObject.StatusId = Configuration.StatusId;

            _sspContext.Field.Where(x => _fieldMaps.Select(c => c.FieldId).Contains(x.FieldId)).ToList().GroupBy(p => p.FieldType, (key, groups) => new { FieldType = key, Fields = groups.ToList() }).ToList().ForEach(c =>
            {
                FillFields(c.FieldType.ClassName, c.Fields);
            });
            var obj = this.GetObject();
            _sspContext.ObjectData.Add(obj);

            var t = await _sspContext.SaveChangesAsync();
            return obj;
        }


        public void AddPhoto(int fieldId, string[] names)
        {
            for (int i = 0; i < names.Count(); i++)
            {
                _baseObject.FieldValueImage.Add(new FieldValueImage() { FieldId = fieldId, Value = names[i] });
            }
        }

        public ObjectData GetObject()
        {
            return _baseObject;
        }

        public bool hasPhotos()
        {
            return _baseObject.FieldValueImage.Any();
        }

        /// <summary>
        /// Метод заполняет поля, имеющих один тип поля, для инофрмационного объекта на основе данных полученных из строки таблицы DataTable
        /// и карты преобразования, которая содержит набор соответствий между идентификатором поля типа объектов и номером столбца, из которого получаем значение для данного поля.
        /// </summary>
        /// <param name="fieldTypeClass">Наименование класса заполняемых полей.</param>
        /// <param name="fieldIds">Идентификаторы полей одного типа полей </param>
        /// <param name="maps">Карта преобразования, содержащая набор соответствий между идентификатором поля типа объектов и номером столбца, из которого получаем значение для данного поля.</param>
        /// <param name="dataRow">строка таблицы DataTable, из которой будут браться значения полей инофрмационного объекта</param>
        internal virtual void FillFields(string fieldTypeClass, List<Field> fields)
        {
            // Поля "ссылка на ИО" и "двойная ссылка на ИО" не импортируются с помощью таблицы DataTable. Плоский импорт, без связанных информационных объектов.
            if (!Configuration.FieldTypes.Contains(fieldTypeClass)||fieldTypeClass == "SSP_Dictionary")
                return;

            var name = String.Concat("FieldValue", fieldTypeClass.Substring(4));
            var fieldProperty = Type.GetType(string.Concat("Main1.", name));
            if (fieldProperty == null)
                return;
            var propInfo = typeof(ObjectData).GetProperties().FirstOrDefault(v => v.Name == name);
            if (propInfo == null)
                return;

            // Создаем типизированный список
            var genericBase = typeof(List<>);
            var combinedType = genericBase.MakeGenericType(fieldProperty);

            var collection = Activator.CreateInstance(combinedType);

            fields.ForEach(p =>
            {
                var map = _fieldMaps.FirstOrDefault(c => c.FieldId == p.FieldId);
                if (map == null || map.HeaderIds == null || map.HeaderIds.Count() < 1 || map.FieldId < 1)
                    return;

                var tableValues = getValueFromTable(map);

                if (String.IsNullOrWhiteSpace(tableValues))
                    return;

                try
                {
                    var typedValue = Activator.CreateInstance(fieldProperty);
                    var fieldIdProp = fieldProperty.GetProperty("FieldId");
                    if (fieldIdProp == null)
                        return;
                    fieldIdProp.SetValue(typedValue, map.FieldId);

                    var valueProp = fieldProperty.GetProperty("Value");
                    if (valueProp == null)
                        return;

                    var v = Cast(tableValues, valueProp.PropertyType);
                    if (v == null || (valueProp.PropertyType == typeof(String) && String.IsNullOrWhiteSpace(v as String)))
                        return;
                    valueProp.SetValue(typedValue, v);

                        // И записываем его.
                        collection.GetType().InvokeMember("Add", System.Reflection.BindingFlags.Default | System.Reflection.BindingFlags.InvokeMethod, null, collection, new object[] { typedValue });
                }
                catch (Exception e)
                {
                    return;
                }

            });
            propInfo.SetValue(_baseObject, collection);
        }

        internal string getValueFromTable(Map map)
        {
            if (map.HeaderIds.Count() < 2)
                return _row[map.HeaderIds[0]].ToString();
            else
            {
                var val = map.HeaderIds.Select(c => new { id = c, val = Int32.TryParse(c, out int id) ? _row[id].ToString() : "" }).Where(c => !String.IsNullOrWhiteSpace(c.val)).Select(x => String.Concat(_headerTitles[x.id], ": ", x.val + ".")).ToArray();
                return String.Join("\n", val);
            }
        }

        internal virtual void FillOnlyEmptyFields(string fieldTypeClass, List<Field> fields)
        {
            // Поля "ссылка на ИО" и "двойная ссылка на ИО" не импортируются с помощью таблицы DataTable. Плоский импорт, без связанных информационных объектов.
            if (!Configuration.FieldTypes.Contains(fieldTypeClass))
                return;

            fields.ForEach(p =>
            {
                var map = _fieldMaps.FirstOrDefault(c => c.FieldId == p.FieldId);
                if (map == null || map.HeaderIds == null || map.HeaderIds.Count() < 1 || map.FieldId < 1)
                    return;

                var tableValues = getValueFromTable(map);
                if (String.IsNullOrWhiteSpace(tableValues))
                    return;

                switch (fieldTypeClass)
                {
                    case "SSP_String":
                        if (!_baseObject.FieldValueString.Any(v => v.FieldId == map.FieldId))
                        {
                            _baseObject.FieldValueString.Add(new FieldValueString() { FieldId = map.FieldId, Value = tableValues });
                            ifUpdated = true;
                        }
                        break;
                    case "SSP_Text":
                        if (!_baseObject.FieldValueText.Any(v => v.FieldId == map.FieldId))
                        {
                            _baseObject.FieldValueText.Add(new FieldValueText() { FieldId = map.FieldId, Value = tableValues });
                            ifUpdated = true;
                        }
                        break;
                    case "SSP_FormattedText":
                        if (!_baseObject.FieldValueFormattedText.Any(v => v.FieldId == map.FieldId))
                        {
                            _baseObject.FieldValueFormattedText.Add(new FieldValueFormattedText() { FieldId = map.FieldId, Value = tableValues });
                            ifUpdated = true;
                        }
                        break;
                    case "SSP_Date":
                        var val = Cast(tableValues, typeof(DateTime));
                        if (!_baseObject.FieldValueDate.Any(v => v.FieldId == map.FieldId) && val != null)
                        {
                            _baseObject.FieldValueDate.Add(new FieldValueDate() { FieldId = map.FieldId, Value = val });
                            ifUpdated = true;
                        }
                        break;

                    default:
                        break;
                }
            });
        }

        //public void setDictionaryValue(List<DictionaryMap> maps)
        //{
        //    maps.ForEach(map =>
        //    {
        //        if (map == null || String.IsNullOrWhiteSpace(map.HeaderId) || map.FieldId < 1)
        //            return;

        //        if (_baseObject.FieldValueDictionary.Any(v => v.FieldId == map.FieldId))
        //            return;

        //        var tableValues = _row[map.HeaderId].ToString().Trim().ToLower();
        //        if (String.IsNullOrWhiteSpace(tableValues))
        //            return;

        //        var items = _sspContext.DictionaryItem.Where(k => k.DictionaryId == map.DictionaryId && (k.TranslateDictionaryItem.Any(n => n.TranslateConstructor.Culture == "rus") ? k.TranslateDictionaryItem.First(n => n.TranslateConstructor.Culture == "rus").TranslateConstructor.Title : k.Title).ToLower().Contains(tableValues)).ToList();

        //        if (items.Count() != 1)
        //            return;
        //        _baseObject.FieldValueDictionary.Add(new FieldValueDictionary() { FieldId = map.FieldId, Value = items[0].DictionaryItemId });
        //        ifUpdated = true;
               
        //    });
        //}

        public void setDictionaryValue(List<DictionaryMap> maps)
        {
            maps.ForEach(map =>
            {
                if (map == null || string.IsNullOrWhiteSpace(map.HeaderId) || map.FieldId < 1)
                    return;

                if (_baseObject.FieldValueDictionary.Any(v => v.FieldId == map.FieldId))
                    return;

                var tableValues = _row[map.HeaderId].ToString().Trim().ToLower();
                if (string.IsNullOrWhiteSpace(tableValues))
                    return;

                foreach (var tv in tableValues.Split("###").Select(p => p.Trim()))
                {
                    var items = _sspContext.DictionaryItem.Where(k => k.DictionaryId == map.DictionaryId && (k.TranslateDictionaryItem.Any(n => n.TranslateConstructor.Culture == "rus") ? k.TranslateDictionaryItem.First(n => n.TranslateConstructor.Culture == "rus").TranslateConstructor.Title : k.Title).ToLower().Contains(tv)).ToList();

                    var val = -1;
                    if (items.Count() == 1)
                        val = items[0].DictionaryItemId;
                    else if (items.Count() > 1)
                    {
                        var strict = items.FirstOrDefault(i => i.Title.ToLower().Trim() == tv);
                        if (strict != null)
                            val = strict.DictionaryItemId;
                    }
                    if (val < 0)
                        return;

                    _baseObject.FieldValueDictionary.Add(new FieldValueDictionary() { FieldId = map.FieldId, Value = val });
                    ifUpdated = true;
                };
            });
        }

        internal dynamic Cast(dynamic obj, Type castTo)
        {
            if (castTo == typeof(DateTime))
            {
                if (DateTime.TryParse(obj, out DateTime outresult))
                    return outresult;
                else
                    return null;
            }

            return Convert.ChangeType(obj, castTo);
        }
    }
}
