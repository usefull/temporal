using Main1;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ICD_import_razorPages_core
{
    public class ObjectDataWithPhotoHandler:IObjectDataHandler
    {
        private string _photoPath;
        private int _photoFieldId;
        private List<string> _photos;
        private int[] _objectKeyHeaderIds;

        public ObjectDataWithPhotoHandler(string path, int photoFieldId, params int[] headerIds)
        {
            _photoPath = path;
            _photoFieldId = photoFieldId;
            _objectKeyHeaderIds = headerIds;
            if (!Directory.Exists(_photoPath))
                throw new DirectoryNotFoundException();

            _photos = Directory.GetFiles(_photoPath).Select(c=> Path.GetFileName(c)).ToList();
        }

        public void SetParameters(params int[] headerIds)
        {
            _objectKeyHeaderIds = headerIds;
        } 

        public string[] AddPhoto(IObjectDataFactory factory)
        {
            var sspContext = new SSP_DB_SOIContext();
            if(factory.hasPhotos())
                return new string[] { };

            var key = factory.GetObjectDataKey(_objectKeyHeaderIds);
            if (String.IsNullOrWhiteSpace(key))
                return new string[] { };
            var ph = _photos.Where(c => c.ToLower().Contains(key.ToLower().Replace(".", ""))).ToArray();
            ph = ph.Except(sspContext.FieldValueImage.Where(c => ph.Contains(c.Value)).Select(x => x.Value).ToArray()).ToArray();
            factory.AddPhoto(_photoFieldId, ph);
            return ph;
        }
    }
}
