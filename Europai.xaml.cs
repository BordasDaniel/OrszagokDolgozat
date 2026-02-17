using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace OrszagokDolgozat
{
    /// <summary>
    /// Interaction logic for Europai.xaml
    /// </summary>
    public partial class Europai : Window
    {
        ObservableCollection<Orszag> europaiOrszagok = [];

        public Europai()
        {
            InitializeComponent();
        }

        public Europai(List<Orszag> europaiOrszagok)
        {
            InitializeComponent();
            this.europaiOrszagok = new ObservableCollection<Orszag>(europaiOrszagok);
            lsbEuropaiOrszagok.ItemsSource = this.europaiOrszagok;
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {

            SaveFileDialog sfd = new();
            sfd.Title = "Fájl mentése";
            sfd.Filter = "Szöveges dokumentum (*.txt)|*.txt|Minden fájl (*.*)|*.*";
            sfd.FileName = "Europaiak.txt";
            try
            {
                if (sfd.ShowDialog() == true)
                {
                    using (StreamWriter sw = new(sfd.FileName, false, Encoding.UTF8))
                    {
                        foreach (Orszag orszag in europaiOrszagok)
                        {
                            sw.WriteLine($"{orszag.OrszagNev}\n{orszag.Nepesseg}\n{orszag.Kontinens}");
                        }
                        MessageBox.Show($"Sikeresen mentve: {europaiOrszagok.Count} ország", "Információ", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hiba történt a fájl mentése során: {ex.Message}", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
