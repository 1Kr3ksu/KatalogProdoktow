using System.Text;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Collections.ObjectModel;
using System.Linq;
using System.ComponentModel;

namespace KatalogProdoktow
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        //jeżeli potrzebujemy skorzystać z czegoś przez data binding to musi być publiczne i
        //musi być własnością (property) , a nie polem (field) - musi mieć get i set
        public ObservableCollection<Produkt> produkty { get; set; } = new ObservableCollection<Produkt>();
        private ICollectionView widok;
        public MainWindow()
        {
            InitializeComponent();
            ListaProduktow.ItemsSource = produkty;
            KategorieComboBox.ItemsSource = new string[] { "Elektronika", "Odzież", "Książki", "Meble" };
            KategorieComboBox.SelectedIndex = 0;
            produkty.Add(new Produkt { Nazwa = "Laptop", Cena = 3500, Ilosc = 5, Kategoria = "Elektronika" });
            produkty.Add(new Produkt { Nazwa = "Koszula", Cena = 120, Ilosc = 10, Kategoria = "Odzież" });
            produkty.Add(new Produkt { Nazwa = "Słuchawki", Cena = 250, Ilosc = 0, Kategoria = "Elektronika" });
            produkty.Add(new Produkt { Nazwa = "Monitor", Cena = 900, Ilosc = 3, Kategoria = "Elektronika" });
            produkty.Add(new Produkt { Nazwa = "Kurtka", Cena = 450, Ilosc = 2, Kategoria = "Odzież" });
            produkty.Add(new Produkt { Nazwa = "Lalka (powieść)", Cena = 39, Ilosc = 25, Kategoria = "Książki" });
            produkty.Add(new Produkt { Nazwa = "Atlas świata", Cena = 89, Ilosc = 0, Kategoria = "Książki" });
            produkty.Add(new Produkt { Nazwa = "Krzesło biurowe", Cena = 650, Ilosc = 4, Kategoria = "Meble" });
            DataContext = this;
            List<Produkt> tanieProdukty = new List<Produkt>();
            foreach (var produkt in produkty)
            {
                if (produkt.Cena < 100)
                {
                    tanieProdukty.Add(produkt);
                }
            }
               
            var tanieProduktyLinq = produkty.Where(p => p.Cena < 100).ToList();
       
            var tanieProduktyLinqSorted = tanieProduktyLinq.OrderBy(p => p.Cena).ToList();
         
        
            var elektronikaProdukty = produkty.Where(p => p.Kategoria == "Elektronika").ToList();
          
             var pierwszyProdukt = produkty.FirstOrDefault(p => p.Kategoria == "Elektronika");
            DataContext = this;
            widok = CollectionViewSource.GetDefaultView(produkty);
            widok.Filter = PasujeDoFiltra;
            ListaProduktow.ItemsSource = widok;
            FiltrKategoriiComboBox.ItemsSource = new string[] { "Wszystkie", "Elektronika", "Odzież", "Książki", "Meble" };
            FiltrKategoriiComboBox.SelectedIndex = 0;
            SortowanieComboBox.ItemsSource = new string[] { "Brak", "Alfabetycznie", "Cena rosnąco", "Cena Malejąco" };
            SortowanieComboBox.SelectedIndex = 0;
        }

        private bool PasujeDoFiltra(object o)
        {
            if (o is not Produkt p) return false;

            string szukanaNazwa = SzukajTextBox.Text.Trim().ToLower();
           
            bool nazwaPasuje= string.IsNullOrEmpty(szukanaNazwa) || p.Nazwa.ToLower().Contains(szukanaNazwa);
            bool kategoriaPasuje = FiltrKategoriiComboBox.SelectedItem as string == "Wszystkie" || p.Kategoria == FiltrKategoriiComboBox.SelectedItem as string;
            return nazwaPasuje && kategoriaPasuje;
        }
        private void SzukajTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            widok?.Refresh(); //odświeżamy widok, żeby zastosować filtr
        }

        private void FiltrKategoriiComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            widok?.Refresh();
        }
        private void LinqTest(object sender, RoutedEventArgs e)
        {
            List<Produkt> braki = produkty.Where(p => p.Ilosc == 0).ToList();
            List<String> brakiNazwy = braki.Select(p => p.Nazwa).ToList();

            string brakNaStanie = String.Join(", ", brakiNazwy);
            WynikTextblock.Text = brakNaStanie.Length > 0
                ? $"Brak na stanie: {brakNaStanie}"
                : "Wszystkie produkty są dostępne.";
        }

        private void Oblicz(object sender, RoutedEventArgs e)
        {
            string nazwa = NazwaTextBox.Text;
            string kategoria = KategorieComboBox.Text;
            string promocja = PromocjaCheckBox.IsChecked == true ? "Tak" : "Nie";

            // Sprawdzenie ceny
            string cenaText = CenaTextBox.Text;

            if (!double.TryParse(cenaText, out double cena))
            {
                WynikTextblock.Text = "Błąd: Wprowadź poprawną cenę!";
                return;
            }

            if (cena < 0)
            {
                WynikTextblock.Text = "Błąd: Cena nie może być ujemna!";
                return;
            }

            // Sprawdzenie ilości
            string iloscText = IloscTextBox.Text;

            if (!int.TryParse(iloscText, out int ilosc))
            {
                WynikTextblock.Text = "Błąd: Wprowadź poprawną ilość!";
                return;
            }

            if (ilosc < 0)
            {
                WynikTextblock.Text = "Błąd: Ilość nie może być ujemna!";
                return;
            }



            // Obliczenie wartości zamówienia
            double wartoscZamowienia = cena * ilosc;

            // Rabat 10%, jeśli zaznaczono promocję
            if (PromocjaCheckBox.IsChecked == true)
            {
                wartoscZamowienia *= 0.90;
            }

            // Wyświetlenie wszystkich informacji
            WynikTextblock.Text = $"{NazwaTextBox.Text} ({kategoria}): {wartoscZamowienia:F2} zł";

        }
        private void DodajProdukt(object sender, RoutedEventArgs e)
        {
            string nazwa = NazwaTextBox.Text;
            double cena = double.Parse(CenaTextBox.Text);
            int ilosc = int.Parse(IloscTextBox.Text);
            string kategoria = KategorieComboBox.SelectedItem as string ?? "brak kategorii";

            produkty.Add(new Produkt { Nazwa = nazwa, Cena = cena, Ilosc = ilosc, Kategoria = kategoria });

        }

        private void UsunProdukt(object sender, RoutedEventArgs e)
        {
            if (ListaProduktow.SelectedItem is Produkt wybranyProdukt)
            {
                produkty.Remove(wybranyProdukt);
            }
            else
            {
                MessageBox.Show("Nie wybrano produktu do usunięcia.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }
        private void PokazZaznaczony(object sender, SelectionChangedEventArgs e)
        {
            if (ListaProduktow.SelectedItem is not Produkt p) return;
        
            NazwaTextBox.Text = p.Nazwa;
            CenaTextBox.Text = p.Cena.ToString("F2");
            IloscTextBox.Text = p.Ilosc.ToString();
        }
        private void Zapisz(object sender, RoutedEventArgs e)
        {
            if (ListaProduktow.SelectedItem is not Produkt p) return;
            if (!double.TryParse(CenaTextBox.Text, out double cena) || cena < 0) return;
            if (!int.TryParse(IloscTextBox.Text, out int ilosc) || ilosc < 0) return;
            string nazwa = NazwaTextBox.Text;
            p.Nazwa = nazwa;
            p.Cena = cena;
            p.Ilosc = ilosc;
            WynikTextblock.Text = $"Zapisano zmiany dla produktu: {p.Nazwa}";

        }

        private void SortowanieComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (widok == null) return;

            widok.SortDescriptions.Clear();

            switch (SortowanieComboBox.SelectedItem as string)
            {
                case "Alfabetycznie":
                    widok.SortDescriptions.Add(new SortDescription("Nazwa", ListSortDirection.Ascending));
                    break;
                case "Cena rosnąco":
                    widok.SortDescriptions.Add(new SortDescription("Cena", ListSortDirection.Ascending));
                    break;
                case "Cena malejąco":
                    widok.SortDescriptions.Add(new SortDescription("Cena", ListSortDirection.Descending));
                    break;
                default:
                    // Brak sortowania
                    break;
            }
        }
    }
}
