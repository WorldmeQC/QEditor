using System;
using System.Collections.Generic;
using System.Text;

namespace QEditor.Core
{
    public class QEditorConfiguration
    {
        public string Theme { get; set; } = "vs-light";

        public bool ReadOnly { get; set; }

        public string Language { get; set; } = "json";

        public string Value { get; set; } = "{}";

        public int FontSize { get; set; } = 20;

        public bool MinimapEnabled { get; set; } = true;

        public int TabSize { get; set; } = 4;
    }

}
