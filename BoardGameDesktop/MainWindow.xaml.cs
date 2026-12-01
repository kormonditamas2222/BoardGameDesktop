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

namespace BoardGameDesktop
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            try
            {
                dgBoardGames.ItemsSource = Database.GetAllBoardGames();
                cbCategory.ItemsSource = Database.GetCategories();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba történt az adatok betöltésekor: " + ex.Message, "Adatbázis hiba", MessageBoxButton.OK, MessageBoxImage.Error);
                Application.Current.Shutdown();
            }
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbName.Text) || cbCategory.SelectedItem == null || string.IsNullOrWhiteSpace(tbPlayers.Text))
            {
                MessageBox.Show("Kérlek töltsd ki az összes mezőt!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!int.TryParse(tbPlayers.Text, out int players) || players < 1)
            {
                MessageBox.Show("Kérlek egy egynél nagyobb számot adj meg a játékosok számának!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                Database.AddBoardGame(tbName.Text, cbCategory.Text, players);
                dgBoardGames.ItemsSource = Database.GetAllBoardGames();
                cbCategory.ItemsSource = Database.GetCategories();
                tbName.Clear();
                cbCategory.SelectedItem = null;
                tbPlayers.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba történt a társasjáték hozzáadása közben: " + ex.Message, "Adatbázis hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}