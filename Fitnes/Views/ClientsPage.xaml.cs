using System;
using System.Windows;
using System.Windows.Controls;
using Fitnes.Models;
using Fitnes.Services;
using Fitnes.ViewModels;

namespace Fitnes.Views
{
    public partial class ClientsPage : Page
    {
        private readonly FitnessCenterService _service;
        private readonly ClientsPageViewModel _viewModel;

        public ClientsPage(FitnessCenterService service, string? initialSearchQuery = null)
        {
            InitializeComponent();
            _service = service;
            _viewModel = new ClientsPageViewModel(service);
            DataContext = _viewModel;
            _viewModel.ApplyInitialNavigationParameter(initialSearchQuery);
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.ApplyFilter();
        }

        private void BtnResetSearch_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.ResetFilter();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (!TryReadClientForm(out var client, out var selectedPlan))
            {
                return;
            }

            if (selectedPlan is not null)
            {
                client.SubscriptionEndDate = _viewModel.SubscriptionEndDate ?? DateTime.Today.AddDays(selectedPlan.DurationDays);
                client.RemainingSessions = selectedPlan.IsUnlimited ? 0 : _viewModel.ParseRemainingSessions();
                client.SubscriptionPlan = selectedPlan;
            }

            client.AssignedTrainer = _viewModel.SelectedTrainer;
            _service.AddClient(client, null);
            _viewModel.ResetFilter();
            _viewModel.ClearForm();
            MessageBox.Show("Клієнта додано до бази.", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel.SelectedClient is null)
            {
                MessageBox.Show("Оберіть клієнта зі списку.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (!TryReadClientForm(out var formClient, out var selectedPlan))
            {
                return;
            }

            _viewModel.SelectedClient.FullName = formClient.FullName;
            _viewModel.SelectedClient.Phone = formClient.Phone;
            _viewModel.SelectedClient.BirthDate = formClient.BirthDate;
            _viewModel.SelectedClient.AssignedTrainer = _viewModel.SelectedTrainer;
            _viewModel.SelectedClient.SubscriptionPlan = selectedPlan;
            _viewModel.SelectedClient.SubscriptionEndDate = _viewModel.SubscriptionEndDate;
            _viewModel.SelectedClient.RemainingSessions = selectedPlan?.IsUnlimited == true ? 0 : _viewModel.ParseRemainingSessions();

            _service.UpdateClient(_viewModel.SelectedClient, selectedPlan);
            _viewModel.ApplyFilter();
            MessageBox.Show("Дані клієнта оновлено.", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel.SelectedClient is not Client client)
            {
                MessageBox.Show("Оберіть клієнта для видалення.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            _service.DeleteClient(client);
            _viewModel.ResetFilter();
            _viewModel.ClearForm();
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.ClearForm();
        }

        private bool TryReadClientForm(out Client client, out SubscriptionPlan? selectedPlan)
        {
            client = new Client();
            selectedPlan = _viewModel.SelectedPlan;

            if (string.IsNullOrWhiteSpace(_viewModel.FullName)
                || string.IsNullOrWhiteSpace(_viewModel.Phone)
                || _viewModel.BirthDate is null)
            {
                MessageBox.Show("Заповніть ПІБ, телефон і дату народження.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            client.FullName = _viewModel.FullName.Trim();
            client.Phone = _viewModel.Phone.Trim();
            client.BirthDate = _viewModel.BirthDate.Value;
            return true;
        }
    }
}
