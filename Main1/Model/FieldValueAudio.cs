using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class FieldValueAudio
    {
        public int FieldValueAudioId { get; set; }
        public int FieldId { get; set; }
        public int ObjectDataId { get; set; }
        public string Value { get; set; }
        public string Description { get; set; }
        public int Weight { get; set; }
        public string ContentType { get; set; }
        public string Path { get; set; }

        public virtual Field Field { get; set; }
        public virtual ObjectData ObjectData { get; set; }
    }
}
