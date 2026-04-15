using ICD_import_razorPages_core.Services;
using Main1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ICD_import_razorPages_core
{
    public interface IObjectToObjectFactory
    {
        bool FillOnlyEmptyField(Field field);
        void DeleteFromObject();
        int GetUpdated();
    }
    public class ObjectToObjectFactory: IObjectToObjectFactory
    {
        private ObjectData _toObjectData;
        private ObjectData _fromObjectData;
        private bool _ifDeleteFrom;

        private SSP_DB_SOIContext _sspContext;
        public ObjectToObjectFactory(int toObjectDataId, int fromObjectDataId, bool ifDeleteFrom)
        {
            _sspContext = new SSP_DB_SOIContext();
            _ifDeleteFrom = ifDeleteFrom;
            _toObjectData = _sspContext.ObjectData.Find(toObjectDataId);
            _fromObjectData = _sspContext.ObjectData.Find(fromObjectDataId);
        }

        public void DeleteFromObject()
        {
            _sspContext.ObjectData.Remove(_fromObjectData);
            _sspContext.SaveChanges();
        }

        public int GetUpdated()
        {
           return _toObjectData.ObjectDataId;
        }

        public bool FillOnlyEmptyField(Field field)
        {
            // Поля "ссылка на ИО" и "двойная ссылка на ИО" не импортируются с помощью таблицы DataTable. Плоский импорт, без связанных информационных объектов.
            if (!Configuration.FieldTypes.Contains(field.FieldType.ClassName))
                return false;

                switch (field.FieldType.ClassName)
                {
                    case "SSP_String":
                    var val = _fromObjectData.FieldValueString.Any(v => v.FieldId == field.FieldId) ? _fromObjectData.FieldValueString.First(v => v.FieldId == field.FieldId).Value : "";
                    if (!_toObjectData.FieldValueString.Any(v => v.FieldId == field.FieldId) && !String.IsNullOrWhiteSpace(val))
                    {
                        _toObjectData.FieldValueString.Add(new FieldValueString() { FieldId = field.FieldId, Value = val });
                        _sspContext.SaveChanges();
                        return true;
                    }
                        
                        break;
                    case "SSP_Text":
                    var val2 = _fromObjectData.FieldValueText.Any(v => v.FieldId == field.FieldId) ? _fromObjectData.FieldValueText.First(v => v.FieldId == field.FieldId).Value : "";
                    if (!_toObjectData.FieldValueText.Any(v => v.FieldId == field.FieldId) && !String.IsNullOrWhiteSpace(val2))
                    {
                        _toObjectData.FieldValueText.Add(new FieldValueText() { FieldId = field.FieldId, Value = val2 });
                        _sspContext.SaveChanges();
                        return true;
                    }
                    break;
                    case "SSP_FormattedText":
                    var val3 = _fromObjectData.FieldValueFormattedText.Any(v => v.FieldId == field.FieldId) ? _fromObjectData.FieldValueFormattedText.First(v => v.FieldId == field.FieldId).Value : "";
                    if (!_toObjectData.FieldValueFormattedText.Any(v => v.FieldId == field.FieldId) && !String.IsNullOrWhiteSpace(val3))
                    {
                        _toObjectData.FieldValueFormattedText.Add(new FieldValueFormattedText() { FieldId = field.FieldId, Value = val3 });
                        _sspContext.SaveChanges();
                        return true;
                    }
                    break;
                    default:
                        break;
                }

            
            return false;
        }
    }
}
