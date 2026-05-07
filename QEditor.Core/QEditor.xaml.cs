using Microsoft.Web.WebView2.Core;
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace QEditor.Core
{
    /// <summary>
    /// QEditor.xaml 的交互逻辑
    /// </summary>
    public partial class QEditor : UserControl
    {
        private const string EDITOR_URL = $"https://qeditor/index.html";

        public QEditorConfiguration Configuration { get; set; } = new();


        public event EventHandler<EventArgs> EditorReady;

        public event EventHandler<EventArgs> MarkersChanged;

        private readonly ObservableCollection<Marker> markers = [];

        private static readonly JsonSerializerOptions configurationSerializationOptions = new()
        {
            IndentSize = 2,
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        };

        public QEditor()
        {
            InitializeComponent();

            Loaded += JsonEditorControl_Loaded;
        }

        private async void JsonEditorControl_Loaded(object sender, System.Windows.RoutedEventArgs e)
        {
            // 等待 webview 初始化完成
            await WebView.EnsureCoreWebView2Async();

            WebView.CoreWebView2.AddWebResourceRequestedFilter(
            $"https://*/*",
            CoreWebView2WebResourceContext.All,
            CoreWebView2WebResourceRequestSourceKinds.All);

            WebView.CoreWebView2.WebResourceRequested += WebResourceRequestHandler;

            WebView.CoreWebView2.Navigate(EDITOR_URL);

            // 初始化编辑器
            WebView.CoreWebView2.NavigationCompleted += async (_, _) =>
            {
                string json = JsonSerializer.Serialize(Configuration, configurationSerializationOptions);
                WebView.CoreWebView2.PostWebMessageAsJson(json);
            };

            // 收到信息后
            WebView.CoreWebView2.WebMessageReceived += (_, e) =>
            {
                string json = e.WebMessageAsJson;
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                var message = JsonSerializer.Deserialize<QEditorWebMessage<object>>(json, options);
                switch (message.Type)
                {
                    case MessageType.EditorReady:
                        EditorReady?.Invoke(this, EventArgs.Empty);
                        break;
                    case MessageType.Markers:
                        var res = JsonSerializer.Deserialize<QEditorWebMessage<List<Marker>>>(json, options);
                        if (markers.UpdateSorted(res.Data))
                        {
                            MarkersChanged?.Invoke(this, EventArgs.Empty);
                        }
                        break;
                    default:
                        break;
                }
            };

        }

        private void WebResourceRequestHandler(object sender, CoreWebView2WebResourceRequestedEventArgs e)
        {
            if (e.Request.Method != "GET")
            {
                e.Response = WebView.CoreWebView2.Environment.CreateWebResourceResponse(
                    Stream.Null, 405, "Method Not Allowed", string.Empty);
                return;
            }
            var url = new Uri(e.Request.Uri);

            var resource = GetEmbeddedResource(url);

            if (resource is null)
            {
                e.Response = WebView.CoreWebView2.Environment.CreateWebResourceResponse(
                    Stream.Null, 404, "Resource Not Found", string.Empty);
                return;
            }

            var headers = new StringBuilder();
            headers.Append("Content-Type: ");
            headers.Append(resource.ContentType);
            if (resource.ContentLength.HasValue)
            {
                headers.AppendLine();
                headers.Append("Content-Length: ");
                headers.Append(resource.ContentLength.Value);
            }
            e.Response = WebView.CoreWebView2.Environment.CreateWebResourceResponse(
                resource.ResourceStream, 200, "OK", headers.ToString());
        }

        private static readonly Dictionary<string, CompressedResources> embeddedResources = [];

        private static CompressedResources GetEmbeddedResources(string archiveName)
        {
            var ns = typeof(QEditor).Namespace;
            lock (embeddedResources)
            {
                if (embeddedResources.TryGetValue(archiveName, out CompressedResources result))
                {
                    return result;
                }
                else
                {
                    try
                    {
                        var cr = new CompressedResources($"{ns}.{archiveName}.zip");
                        embeddedResources.Add(archiveName, cr);
                        return cr;
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine(ex);
                        embeddedResources.Add(archiveName, null);
                        return null;
                    }
                }
            }
        }

        private static WebResource GetEmbeddedResource(Uri url)
        {
            var archiveName = url.Host;
            var archive = GetEmbeddedResources(archiveName);
            if (archive is null)
            {
                Debug.WriteLine("Embedded compressed resources not found: " + archiveName);
                return null;
            }
            var resource = archive.GetResource(url.AbsolutePath);
            if (resource is null)
            {
                Debug.WriteLine("Compressed resource not found: " + archiveName + ":" + url.AbsolutePath);
                return null;
            }
            return resource;
        }



        public async Task<IList<Marker>> GetMarkers()
        {
            return markers;
        }


        public async Task FormatContentAsync()
        {
            var jsCode = $"qEditor.format();";
            await WebView.ExecuteScriptAsync(jsCode);
        }



        public async Task LoadContentAsync(string text, string language, string filename)
        {
            var jsonText = JsonSerializer.Serialize(text);
            var jsCode = $"qEditor.setContent({jsonText});";
            await WebView.ExecuteScriptAsync(jsCode);
        }

        public async Task<string> GetContentAsync()
        {
            var jsonResult = await WebView.ExecuteScriptAsync("qEditor.getContent()");
            var text = JsonSerializer.Deserialize<string>(jsonResult);
            return text.Replace(@"\n", Environment.NewLine);
        }
    }
}
