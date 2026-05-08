using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace QEditor.Test
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Format_Click(object sender, RoutedEventArgs e)
        {
            editor.FormatContentAsync();
        }
        private void Minify_Click(object sender, RoutedEventArgs e)
        {
            var a = editor.GetMarkers().Result;
        }
        private async void Escape_Click(object sender, RoutedEventArgs e)
        {
            var text = await editor.GetContentAsync();
        }
        private void Unescape_Click(object sender, RoutedEventArgs e)
        {
            editor.FormatContentAsync();
        }
        private void RemoveComment_Click(object sender, RoutedEventArgs e)
        {
            editor.FormatContentAsync();
        }
    }
}