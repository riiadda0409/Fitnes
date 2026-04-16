using System.Windows;
using Fitnes.Services;

namespace Fitnes
{
    public partial class MainWindow : Window
    {
        private readonly FitnessCenterService _service;

        public MainWindow(FitnessCenterService service)
        {
            InitializeComponent();
            _service = service;

            MainFrame.Navigate(new Views.HomePage(_service));
        }

        private void BtnMenuHome_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Views.HomePage(_service));
        }

        private void BtnMenuClients_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Views.ClientsPage(_service));
        }

        private void BtnMenuStats_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Views.StatsPage(_service));
        }

        private void BtnMenuSettings_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Views.SettingsPage(_service));
        }
    }
}