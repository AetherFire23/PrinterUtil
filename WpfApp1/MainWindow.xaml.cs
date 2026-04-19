using System.Diagnostics;
using System.Drawing.Printing;
using System.Management;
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
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.Management;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private List<MyPrinterInfo> _infos = new List<MyPrinterInfo>();
        public MainWindow()
        {
            InitializeComponent();

            _infos = GetPrinterInfos();



            RefreshView(); // ← controls are guaranteed to exist here



            this.myTxtBox.Focus();

            this.Title = "Print util";

        }
        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {

        }
        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            DisplayPrintersWithFuzzySearch();
        }

        private void RefreshView()
        {

            DisplayPrintersWithFuzzySearch();
        }

        private void RefereshButtons()
        {
            bool areButtonsEnabled = this.printersListView.SelectedItem is not null;
            this.ButtonSimple.IsEnabled = areButtonsEnabled;
            this.ButtonComplex.IsEnabled = areButtonsEnabled;
        }

        private void DisplayPrintersWithFuzzySearch()
        {
            this.printersListView.Items.Clear();
            var filteredPrinters = _infos.Where(x => x.Name.ToLower().Contains(this.myTxtBox.Text)).ToList();

            foreach (var item in filteredPrinters)
            {
                if (item != this.printersListView.SelectedItem)
                {
                    this.printersListView.Items.Add(item);
                }
            }
        }

        private List<MyPrinterInfo> GetPrinterInfos()
        {
            List<MyPrinterInfo> printerInfos = [];

            // For each WMI printer that existts
            foreach (ManagementObject p in new ManagementObjectSearcher("SELECT * FROM Win32_Printer").Get())
            {
                MyPrinterInfo myPrinterInfo = new MyPrinterInfo();
                // Build a new PrinterInfo
                foreach (var prop in p.Properties)
                {
                    if (prop.Name == "Name")
                    {
                        myPrinterInfo.Name = (string)prop.Value;
                    }

                    if (prop.Name == "PrinterStatus")
                    {
                        myPrinterInfo.PrinterStatus = ((UInt16)prop.Value).ToString();
                    }


                    if (prop.Name == "DetectedErrorState")
                    {
                        myPrinterInfo.DetectedErrorState = ((UInt16)prop.Value).ToString();
                    }

                    if (prop.Name == "ExtendedPrinterStatus")
                    {
                        myPrinterInfo.ExtendedPrinterStatus = ((UInt16)prop.Value).ToString();
                    }

                    if (prop.Name == "ErrorDescription")
                    {
                        myPrinterInfo.ErrorDescription = (string)prop.Value;
                    }

                    Trace.WriteLine($"{prop.Name}: {prop.Value}");
                }

                printerInfos.Add(myPrinterInfo);
            }

            return printerInfos;
        }

        private void printersListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            MyPrinterInfo selectedItem = this.printersListView.SelectedItem as MyPrinterInfo;
            if (selectedItem is not null)
            {
                this.PrinterNameLabel.Content = selectedItem.ToString();
                this.PrinterStatusLabel.Content = selectedItem.PrinterStatus;
                this.DetectedErrorState.Content = selectedItem.DetectedErrorState;
                this.ExtendedPrinterStatus.Content = selectedItem.ExtendedPrinterStatus;
                this.ErrorDescription.Content = selectedItem.ErrorDescription;

            }
            RefereshButtons();
        }

        private void PrinterButton_Click(object sender, RoutedEventArgs e)
        {
            string printerName = this.printersListView.SelectedItem.ToString();
            PrintDocument doc = new PrintDocument();
            doc.PrinterSettings.PrinterName = printerName;

            if (!doc.PrinterSettings.IsValid)
            {
                Console.WriteLine("Printer not found or invalid: " + printerName);
                return;
            }

            doc.PrintPage += (sender, e) =>
            {
                e.Graphics.DrawString(
                    "=== TEST ===",
                    System.Drawing.SystemFonts.DefaultFont,
                    System.Drawing.Brushes.Black,
                    new PointF(150, 150)
                );
            };

            doc.Print();
        }
        private void PrinterComplexButton_Click(object sender, RoutedEventArgs e)
        {
            string printerName = this.printersListView.SelectedItem.ToString();
            PrintDocument doc = new PrintDocument();
            doc.PrinterSettings.PrinterName = printerName;

            if (!doc.PrinterSettings.IsValid)
            {
                Console.WriteLine("Printer not found or invalid: " + printerName);
                return;
            }

            doc.PrintPage += (sender, e) =>
            {
                var g = e.Graphics;
                var font = new System.Drawing.Font("Arial", 12);
                var smallFont = new System.Drawing.Font("Arial", 8);

                // CMYK primaries approximated in RGB
                (System.Drawing.Color Color, string Label)[] swatches = new[]
                {
                    (Color: System.Drawing.Color.FromArgb(0,   0,   0  ), Label: "Key/Black"),
                    (Color: System.Drawing.Color.FromArgb(0,   188, 227), Label: "Cyan"),
                    (Color: System.Drawing.Color.FromArgb(236, 0,   140), Label: "Magenta"),
                    (Color: System.Drawing.Color.FromArgb(255, 242, 0  ), Label: "Yellow"),
                };
                g.DrawString($"Printed: {DateTime.Now}", smallFont, System.Drawing.Brushes.Gray, new PointF(25, 120));

                int x = 25;
                foreach (var swatch in swatches)
                {
                    // Color block
                    g.FillRectangle(new System.Drawing.SolidBrush(swatch.Color), x, 50, 50, 40);
                    // Border
                    g.DrawRectangle(System.Drawing.Pens.Gray, x, 50, 50, 40);
                    x += 55;
                }

            };

            doc.Print();
        }

        private void ClearClick(object sender, RoutedEventArgs e)
        {
            this.myTxtBox.Text = "";
        }
    }



    public class MyPrinterInfo
    {
        public string Name { get; set; }
        public string PrinterStatus { get; set; }
        public string DetectedErrorState { get; internal set; }
        public object ExtendedPrinterStatus { get; internal set; }
        public object ErrorDescription { get; internal set; }

        public override string ToString()
        {
            return this.Name;
        }
    }
}