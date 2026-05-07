using System.IO;

namespace QEditor.Core;

internal sealed class WebResource(Stream resourceStream, long? contentLength, string contentType)
{
    public Stream ResourceStream { get; } = resourceStream;

    public long? ContentLength { get; } = contentLength;

    public string ContentType { get; } = contentType;
}
