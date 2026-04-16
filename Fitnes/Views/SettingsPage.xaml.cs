using System.Windows.Controls;
using System.Windows;
using Fitnes.Models;
using Fitnes.Services;

namespace Fitnes.Views;

public partial class SettingsPage : Page
{
    private readonly FitnessCenterService _service;

    public SettingsPage(FitnessCenterService service)
    {
        InitializeComponent();
        _service = service;
        CbLanguage.SelectedIndex = LocalizationService.CurrentLanguage == "en-US" ? 1 : 0;
        PlansGrid.ItemsSource = _service.SubscriptionPlans;
        TrainersGrid.ItemsSource = _service.Trainers;
    }

    private void CbLanguage_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (CbLanguage.SelectedItem is ComboBoxItem selectedItem && selectedItem.Tag is string code)
        {
            LocalizationService.SetLanguage(code);
        }
    }

    private void BtnAddPlan_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TxtPlanName.Text)
            || !decimal.TryParse(TxtPlanPrice.Text, out var price)
            || !int.TryParse(TxtPlanDuration.Text, out var duration))
        {
            MessageBox.Show("Заповніть коректно назву, ціну і термін дії.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var sessions = int.TryParse(TxtPlanSessions.Text, out var sessionsValue) ? sessionsValue : 0;
        _service.AddSubscriptionPlan(new SubscriptionPlan
        {
            Name = TxtPlanName.Text.Trim(),
            IsUnlimited = ChkUnlimited.IsChecked == true,
            SessionsCount = sessions,
            Price = price,
            DurationDays = duration
        });

        TxtPlanName.Text = string.Empty;
        TxtPlanSessions.Text = string.Empty;
        TxtPlanPrice.Text = string.Empty;
        TxtPlanDuration.Text = string.Empty;
        ChkUnlimited.IsChecked = false;
    }

    private void BtnDeletePlan_Click(object sender, RoutedEventArgs e)
    {
        if (PlansGrid.SelectedItem is not SubscriptionPlan plan)
        {
            MessageBox.Show("Оберіть абонемент для видалення.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        _service.DeleteSubscriptionPlan(plan);
    }

    private void BtnAddTrainer_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TxtTrainerName.Text)
            || string.IsNullOrWhiteSpace(TxtTrainerSpecialization.Text)
            || !decimal.TryParse(TxtTrainerPrice.Text, out var price))
        {
            MessageBox.Show("Заповніть коректно дані тренера.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        _service.AddTrainer(new Trainer
        {
            FullName = TxtTrainerName.Text.Trim(),
            Specialization = TxtTrainerSpecialization.Text.Trim(),
            PersonalTrainingPrice = price
        });

        TxtTrainerName.Text = string.Empty;
        TxtTrainerSpecialization.Text = string.Empty;
        TxtTrainerPrice.Text = string.Empty;
    }

    private void BtnDeleteTrainer_Click(object sender, RoutedEventArgs e)
    {
        if (TrainersGrid.SelectedItem is not Trainer trainer)
        {
            MessageBox.Show("Оберіть тренера для видалення.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        _service.DeleteTrainer(trainer);
    }
}
