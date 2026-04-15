using ICD_import_razorPages_core.Services;
using Main1;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace ICD_import_razorPages_core
{
    public class ObjectDataFactoryWithEng: ObjectDataFactoryAbstract, IObjectDataFactory
    {
        private DataRow _engRow;
        private Dictionary<string, string> _headerEngTitles;

        public ObjectDataFactoryWithEng(DataRow row, DataRow engRow, int objectTitleHeaderId, List<Map> fieldMaps, Dictionary<string, string> headerTitleIds, Dictionary<string, string> headerEngTitles)
            :base(row, objectTitleHeaderId, fieldMaps, headerTitleIds)
        {
            _engRow = engRow;
            _headerEngTitles = headerEngTitles;
        }

        public override void Fill()
        {
            base.Fill();
            _baseObject.TranslateObjectData.Add(new TranslateObjectData { TranslateData = new TranslateData { Culture = "eng", Title = _engRow[_objectTitleHeaderId].ToString().ToPersonTitle() } });

            //_sspContext.Field.Where(x => _fieldMaps.Select(c => c.FieldId).Contains(x.FieldId)).ToList().GroupBy(p => p.FieldType, (key, groups) => new { FieldType = key, Fields = groups.ToList() }).ToList().ForEach(c =>
            //{
            //    FillFields(c.FieldType.ClassName, c.Fields);
            //});
        }

        internal override void FillFields(string fieldTypeClass, List<Field> fields)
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

                var tableEngValues = getEngValueFromTable(map);

                switch (fieldTypeClass)
                {
                    case "SSP_String":
                            var d = new FieldValueString() { FieldId = map.FieldId, Value = tableValues };
                            if (!String.IsNullOrWhiteSpace(tableEngValues))
                                d.TranslateFieldValueString.Add(new TranslateFieldValueString() { Culture = "eng", Value = tableEngValues });

                            _baseObject.FieldValueString.Add(d);
                        break;
                    case "SSP_Text":
                            var r = new FieldValueText() { FieldId = map.FieldId, Value = tableValues };
                            if (!String.IsNullOrWhiteSpace(tableEngValues))
                                r.TranslateFieldValueText.Add(new TranslateFieldValueText() { Culture = "eng", Value = tableEngValues });

                            _baseObject.FieldValueText.Add(r);
                        break;
                    case "SSP_FormattedText":
                            var b = new FieldValueFormattedText() { FieldId = map.FieldId, Value = tableValues };
                            if (!String.IsNullOrWhiteSpace(tableEngValues))
                                b.TranslateFieldValueFormattedText.Add(new TranslateFieldValueFormattedText() { Culture = "eng", Value = tableEngValues });

                            _baseObject.FieldValueFormattedText.Add(b);
                        break;
                    case "SSP_Date":
                        var val = Cast(tableValues, typeof(DateTime));
                        if (val != null)
                            _baseObject.FieldValueDate.Add(new FieldValueDate() { FieldId = map.FieldId, Value = val });
                        break;
                    default:
                        break;
                }
            });
        }

        internal override void FillOnlyEmptyFields(string fieldTypeClass, List<Field> fields)
        {
            _baseObject.TranslateObjectData.Add(new TranslateObjectData { TranslateData = new TranslateData { Culture = "eng", Title = _engRow[_objectTitleHeaderId].ToString().ToPersonTitle() } });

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
                var tableEngValues = getEngValueFromTable(map);

                switch (fieldTypeClass)
                {
                    case "SSP_String":
                        var field = _baseObject.FieldValueString.FirstOrDefault(v => v.FieldId == map.FieldId);
                        if (field==null)
                        {
                            var v = new FieldValueString() { FieldId = map.FieldId, Value = tableValues };
                            if (!String.IsNullOrWhiteSpace(tableEngValues))
                                v.TranslateFieldValueString.Add(new TranslateFieldValueString() { Culture = "eng", Value = tableEngValues });

                            _baseObject.FieldValueString.Add(v);

                            ifUpdated = true;
                        }
                        else if (!field.TranslateFieldValueString.Any())
                        {
                            if (!String.IsNullOrWhiteSpace(tableEngValues))
                                 field.TranslateFieldValueString.Add(new TranslateFieldValueString() { Culture = "eng", Value = tableEngValues });
                        }
                        break;
                    case "SSP_Text":
                        var field2 = _baseObject.FieldValueText.FirstOrDefault(v => v.FieldId == map.FieldId);
                        if (field2 == null)
                        {
                            var v = new FieldValueText() { FieldId = map.FieldId, Value = tableValues };
                            if (!String.IsNullOrWhiteSpace(tableEngValues))
                                v.TranslateFieldValueText.Add(new TranslateFieldValueText() { Culture = "eng", Value = tableEngValues });

                            _baseObject.FieldValueText.Add(v);
                            ifUpdated = true;
                        }
                        else if (!field2.TranslateFieldValueText.Any())
                        {
                            if (!String.IsNullOrWhiteSpace(tableEngValues))
                                field2.TranslateFieldValueText.Add(new TranslateFieldValueText() { Culture = "eng", Value = tableEngValues });
                        }
                        break;
                    case "SSP_FormattedText":
                        var field3 = _baseObject.FieldValueFormattedText.FirstOrDefault(v => v.FieldId == map.FieldId);
                        if (field3 == null)
                        {
                            var v = new FieldValueFormattedText() { FieldId = map.FieldId, Value = tableValues };
                            if (!String.IsNullOrWhiteSpace(tableEngValues))
                                v.TranslateFieldValueFormattedText.Add(new TranslateFieldValueFormattedText() { Culture = "eng", Value = tableEngValues });

                            _baseObject.FieldValueFormattedText.Add(v);
                            ifUpdated = true;
                        }
                        else if (!field3.TranslateFieldValueFormattedText.Any())
                        {
                            if (!String.IsNullOrWhiteSpace(tableEngValues))
                                field3.TranslateFieldValueFormattedText.Add(new TranslateFieldValueFormattedText() { Culture = "eng", Value = tableEngValues });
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

        private string getEngValueFromTable(Map map)
        {
            if (map.HeaderIds.Count() < 2)
                return _engRow[map.HeaderIds[0]].ToString();
            else
            {
                var val = map.HeaderIds.Select(c => new { id = c, val = Int32.TryParse(c, out int id) ? _engRow[id].ToString() : "" }).Where(c => !String.IsNullOrWhiteSpace(c.val)).Select(x => String.Concat(_headerEngTitles[x.id], ": ", x.val + ".")).ToArray();
                return String.Join("\n", val);
            }
        }


    }
}
