using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Fitnes.Models;
using Fitnes.Services;
using Fitnes.ViewModels;

namespace Fitnes.Views
{
    public partial class HomePage : Page
    {
        private readonly FitnessCenterService _service;
        private readonly HomePageViewModel _viewModel;

        public HomePage(FitnessCenterService service)
        {
            InitializeComponent();
            _service = service;
            _viewModel = new HomePageViewModel(service);
            DataContext = _viewModel;
        }

        private void BtnSaveClient_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_viewModel.NewClientFullName)
                || string.IsNullOrWhiteSpace(_viewModel.NewClientPhone)
                || _viewModel.NewClientBirthDate is null)
            {
                MessageBox.Show("Заповніть усі обов'язкові поля.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!_viewModel.NewClientPhone.All(ch => char.IsDigit(ch) || ch == '+' || ch == ' ' || ch == '-' || ch == '(' || ch == ')'))
            {
                MessageBox.Show("Телефон містить недопустимі символи.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var client = new Client
            {
                FullName = _viewModel.NewClientFullName.Trim(),
                Phone = _viewModel.NewClientPhone.Trim(),
                BirthDate = _viewModel.NewClientBirthDate.Value
            };

            _service.AddClient(client, _viewModel.SelectedPlan);
            _viewModel.LastCreatedClientPhone = client.Phone;
            _viewModel.ResetClientForm();
            MessageBox.Show("Клієнта успішно додано до бази.", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnCheckIn_Click(object sender, RoutedEventArgs e)
        {
            var query = _viewModel.SearchQuery.Trim();
            var client = _service.Clients.FirstOrDefault(c =>
                c.FullName.Contains(query, System.StringComparison.OrdinalIgnoreCase) || c.Phone.Contains(query));

            if (client is null)
            {
                _viewModel.CheckInResult = "Клієнта не знайдено.";
                return;
            }

            var ok = _service.TryCheckIn(client);
            var status = _service.GetSubscriptionStatusText(client);
            _viewModel.CheckInResult = ok
                ? $"Чекін успішний. Статус: {status}, залишок: {(client.SubscriptionPlan?.IsUnlimited == true ? "безліміт" : client.RemainingSessions)}"
                : $"Чекін відхилено. Статус абонемента: {status}";
        }

        private void BtnScheduleSession_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel.SelectedClientForSession is not Client client
                || _viewModel.SelectedTrainer is not Trainer trainer
                || _viewModel.SessionDate is null
                || _viewModel.SelectedSessionTime is not string time)
            {
                MessageBox.Show("Оберіть клієнта, тренера, дату і час.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var parts = time.Split(':');
            var scheduledAt = _viewModel.SessionDate.Value
                .Date
                .AddHours(int.Parse(parts[0]))
                .AddMinutes(int.Parse(parts[1]));

            _service.SchedulePersonalSession(client, trainer, scheduledAt);
            MessageBox.Show("Клієнта записано до тренера.", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnOpenClientBase_Click(object sender, RoutedEventArgs e)
        {
            var phoneToSearch = !string.IsNullOrWhiteSpace(_viewModel.NewClientPhone)
                ? _viewModel.NewClientPhone.Trim()
                : _viewModel.LastCreatedClientPhone;

            NavigationService?.Navigate(new ClientsPage(_service, phoneToSearch));
        }
    }
}
