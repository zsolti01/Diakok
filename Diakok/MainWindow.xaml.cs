using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Diakok
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Diak> diakok = new List<Diak>();

        public MainWindow()
        {
            InitializeComponent();
            Load();
        }

        public void Load()
        {
            string diakokString = File.ReadAllText("diakok.json");
            diakok = JsonSerializer.Deserialize<List<Diak>>(diakokString);
            dGrid.ItemsSource = diakok;
        }

        public void FajlbaIras()
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            string fajlba = JsonSerializer.Serialize(diakok, options);
            File.WriteAllText("diakok.json", fajlba);
        }

        private void btn_Click(object sender, RoutedEventArgs e)
        {
            Diak uj = new Diak(new Nev(knevTextBox.Text, vnevTextBox.Text), telszamTextBox.Text, emailTextBox.Text, int.Parse(penzTextBox.Text), tTipusComboBox.Text);
            diakok.Add(uj);
            dGrid.Items.Refresh();
            FajlbaIras();
        }

        private void btnDel_Click(object sender, RoutedEventArgs e)
        {
            if (dGrid.SelectedItem is Diak)
            {
                var diak = dGrid.SelectedItem as Diak;
                diakok.Remove(diak);
                dGrid.Items.Refresh();
                FajlbaIras();
            }
        }

        private void dGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (dGrid.SelectedItem is Diak)
                {
                    var d = dGrid.SelectedItem as Diak;
                    knevTextBox.Text = d.név.keresztnév;
                    vnevTextBox.Text = d.név.vezetéknév;
                    telszamTextBox.Text = d.telefonszám;
                    emailTextBox.Text = d.emailcím;
                    penzTextBox.Text = "" + d.zsebpénz;
                    tTipusComboBox.Text = d.telefonTípus;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (dGrid.SelectedItem is Diak)
            {
                var d = dGrid.SelectedItem as Diak;
                d.név.keresztnév = knevTextBox.Text;
                d.név.vezetéknév = vnevTextBox.Text;
                d.telefonszám = telszamTextBox.Text;
                d.emailcím = emailTextBox.Text;
                d.zsebpénz = int.Parse(penzTextBox.Text);
                d.telefonTípus = tTipusComboBox.Text;
                dGrid.Items.Refresh();
                FajlbaIras();
            }
        }
    }
}
