using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace QEditor.Core
{
    internal class QEditorWebMessage<T>
    {
        public MessageType Type { get; set; }

        public T Data { get; set; }
    }


    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum MessageType
    {
        EditorReady,
        Markers
    }
}
