using Microsoft.Win32;
using System.Collections.ObjectModel;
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

namespace OrszagokDolgozat
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        static ObservableCollection<Orszag> orszagok = [];

        public MainWindow()
        {
            InitializeComponent();
        }



        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            string[] adat = new string[3];
            int index = 0;
            OpenFileDialog ofd = new();
            ofd.Title = "Fájl megnyitása";
            ofd.Filter = "Szöveges dokumentum (*.txt)|*.txt|Minden fájl (*.*)|*.*";
            try
            {
                if (ofd.ShowDialog() == true)
                {
                   using (StreamReader sr = new StreamReader(ofd.FileName))
                   {
                        while (!sr.EndOfStream)
                        {
                            adat[index] = sr.ReadLine();
                            index++;

                            if (index == 3)
                            {
                                orszagok.Add(new(adat));
                                adat = new string[3];
                                index = 0;
                            }
                        }
                        MessageBox.Show($"Sikeresen beolvasva: {orszagok.Count} ország", "Információ", MessageBoxButton.OK, MessageBoxImage.Information);
                        lsbOrszagok.ItemsSource = orszagok;
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hiba történt a fájl megnyitásakor!", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnKilepes_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void btnMegszamol_Click(object sender, RoutedEventArgs e)
        {
            if (orszagok.Count > 0)
            {
                if (rdbTizmillioMax.IsChecked == true)
                {
                    int count = 0;
                    foreach (var orszag in orszagok)
                    {
                        if (orszag.Nepesseg <= 1000)
                        {
                            count++;
                        }
                    }
                    txtEredmeny.Text = count.ToString();
                }

                else if (rdbTizmillioMin.IsChecked == true)
                {
                    int count = 0;
                    foreach (var orszag in orszagok)
                    {
                        if (orszag.Nepesseg >= 1000)
                        {
                            count++;
                        }
                    }
                    txtEredmeny.Text = count.ToString();
                }
                else
                {
                    MessageBox.Show("Kérem válassza ki a szűrési feltételt!", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            else
            {
                MessageBox.Show("Nincsenek országok a listában!", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
        }

        private void btnKiiratasLegnagyobbKisebb_Click(object sender, RoutedEventArgs e)
        {
            if (cmbLegnagyobbKisebb.SelectedIndex == -1)
            {
                MessageBox.Show("Kérem válassza ki a szűrési feltételt!", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            else
            {
                if(cmbLegnagyobbKisebb.SelectedIndex == 0)
                {

                    Orszag legnagyobb = orszagok.OrderByDescending(o => o.Nepesseg).First();

                    MessageBox.Show($"A legnépesebb ország: {legnagyobb.OrszagNev} - {legnagyobb.Nepesseg} fő", "Információ", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else if (cmbLegnagyobbKisebb.SelectedIndex == 1)
                {
                    Orszag legkisebb = orszagok.OrderBy(o => o.Nepesseg).First();
                    MessageBox.Show($"A legkisebb ország: {legkisebb.OrszagNev} - {legkisebb.Nepesseg} fő", "Információ", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private void btnAtlagNepesseg_Click(object sender, RoutedEventArgs e)
        {
            double atlag = orszagok.Average(o => o.Nepesseg);
            MessageBox.Show($"Az átlag népesség: {atlag} fő", "Információ", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void MenuItem_Click_1(object sender, RoutedEventArgs e)
        {
            List<Orszag> europaiOrszagok = [.. orszagok.Where(o => o.Kontinens.Contains("Európa"))];
            Europai europai = new(europaiOrszagok);
            europai.ShowDialog();
        }
    }
}