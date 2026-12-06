using System.Windows;

namespace Okienkowe_Druga_Próba
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Oblicz(object sender, RoutedEventArgs e)
        {
            if (!double.TryParse(CenaTextBox.Text, out double cena) || cena < 0)
            {
                WynikTextBlock.Text = "Niepoprawna wartość ceny.";
                return;
            }

            if (!int.TryParse(IloscTextBox.Text, out int ilosc) || ilosc < 0)
            {
                WynikTextBlock.Text = "Niepoprawna wartość ilości.";
                return;
            }

            double wartosc = cena * ilosc;
            WynikTextBlock.Text = $"Wartość: {wartosc:F2} zł";
        }
    }
}


