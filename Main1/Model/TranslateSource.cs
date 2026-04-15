using System;
using System.Collections.Generic;

namespace Main1
{
    public partial class TranslateSource
    {
        public int TranslateConstructorId { get; set; }
        public int ObjectDataSourceId { get; set; }

        public virtual ObjectDataSource ObjectDataSource { get; set; }
        public virtual TranslateConstructor TranslateConstructor { get; set; }
    }
}
