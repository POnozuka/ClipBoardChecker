using System.IO;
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

namespace ClipBoardChecker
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

        private void GetFromClipboardButton_Click(object sender, RoutedEventArgs e)
        {
            var formatList = GetClipboardFormatList();

            if(formatList.Count == 0)
            {
                ClipboardDataTypeTextBox.Text = "No data in clipboard.";
                ClipboardContentTextBox.Text = "No data in clipboard.";
                return;
            }

            ClipboardDataTypeTextBox.Text = "";
            foreach (var format in formatList)
            {
                ClipboardDataTypeTextBox.Text += format + "\n";
            }

            if (Clipboard.ContainsText())
            {
                string clipboardText = Clipboard.GetText();
                ClipboardContentTextBox.Text = clipboardText;
                return;
            }
            else
            {
                var dataObject = Clipboard.GetDataObject();
                object raw = dataObject.GetData(formatList[0]);
                {
                    if (raw is byte[] bytes)
                    {
                        ClipboardContentTextBox.Text = Dump(bytes);
                        return;
                    }
                }
                {
                    if (raw is MemoryStream ms)
                    {
                        var bytes = ms.ToArray();
                        ClipboardContentTextBox.Text = Dump(bytes);
                        return;
                    }
                }
                {
                    ClipboardContentTextBox.Text = "Data is not byte[] and MemoryStream";
                }
            }
        }

        private static List<string> GetClipboardFormatList()
        {
            var result = new List<string>();
            IDataObject dataObject = Clipboard.GetDataObject();

            if (dataObject != null)
            {
                // クリップボード内のすべてのフォーマットを取得
                string[] formats = dataObject.GetFormats();

                foreach (string format in formats)
                {
                    result.Add(format);
                }
            }

            return result;
        }
        private static string Dump(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0)
                return string.Empty;

            var sb = new StringBuilder();
            sb.AppendLine("         0  1  2  3  4  5  6  7  8  9  A  B  C  D  E  F");

            for (int i = 0; i < bytes.Length; i += 16)
            {
                sb.Append($"0x{i:X4}: ");

                // Hex part
                for (int j = 0; j < 16; j++)
                {
                    if (i + j < bytes.Length)
                        sb.Append($"{bytes[i + j]:X2} ");
                    else
                        sb.Append("-- ");
                }

                sb.Append(" ");

                // ASCII part
                for (int j = 0; j < 16 && i + j < bytes.Length; j++)
                {
                    byte b = bytes[i + j];
                    sb.Append(b >= 0x20 && b <= 0x7E ? (char)b : '.');
                }

                sb.AppendLine();
            }

            return sb.ToString();
        }
    }
}