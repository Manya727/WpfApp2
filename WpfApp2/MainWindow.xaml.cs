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

namespace WpfApp2
{

    public partial class MainWindow : Window
    {
        private List<string> ajandekok = new List<string>(){

"egy csoki 🍫", "egy forró tea ☕", "egy mosoly 😊", "egy hópihe ❄️",

"egy ölelés 🤗", "egy karácsonyi zene 🎶", "egy meleg pulcsi 🧶",

"egy gyertyafény 🕯️", "egy finom süti 🍪", "egy séta a hóban 🚶‍♀️",

"egy csillagfény ✨", "egy bögre forralt bor 🍷", "egy boldog emlék 💭",

"egy karácsonyi mese 📖", "egy szaloncukor 🍬", "egy kis pihenés 😌",

"egy új remény 💫", "egy meglepetés 🎁", "egy baráti üzenet 💌",

"egy tábla csoki 🍫", "egy nevetés 😂", "egy dal 🎵", "egy ölelés 💖",

"egy karácsonyi csoda 🌟"

};

        public MainWindow()
        {
            InitializeComponent();
        }

        private void  Keszitskalendariumot()
        {
            int sorokszama = 6;
            int oszlopszama = 4;

            for (int i = 0; i < sorokszama; i++)
            {
                mainGrid.RowDefinitions.Add(new RowDefinition());
            }
            for (int i = 0; i < oszlopszama; i++)
            {
                mainGrid.ColumnDefinitions.Add(new ColumnDefinition());
            }
            int index = 0;

            for(int i = 0; i < sorokszama; i++)
{
                for (int j = 0; j < oszlopszama; j++)
                {
                    Button btn = new Button();
                    btn.Content = index; //napok[index].ToString();
                    btn.FontSize = 18;
                    btn.Margin = new Thickness(5);
                    btn.Background = Brushes.LightGoldenrodYellow;
                    btn.Click += Button_Click;
                    Grid.SetRow(btn, i);
                    Grid.SetColumn(btn, j);
                    mainGrid.Children.Add(btn);
                    index++;
                }
            }
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Button b = sender as Button;
            int nap = int.Parse(b.Content.ToString());
            MessageBox.Show($"A main napi ajándékod: {nap}", "Adventi ajándék", MessageBoxButton.OK, MessageBoxImage.Information);
            tb_info.Text = $"A mai napi ajándékod: {ajandekok[nap - 1]}";

        }
    }
}