using System;
using System.Collections.ObjectModel;
using System.Linq;
using Fitnes.Models;
using Fitnes.Services;

namespace Fitnes.ViewModels;

public class ClientsPageViewModel : ObservableObject
{
    private readonly FitnessCenterService _service;
    private string _navigationInfo = string.Empty;
    private bool _showNavigationInfo;
    private string _filterText = string.Empty;
    private Client? _selectedClient;
    private string _fullName = string.Empty;
    private string _phone = string.Empty;
    private DateTime? _birthDate = DateTime.Today.AddYears(-18);
    private SubscriptionPlan? _selectedPlan;
    private string _remainingSessionsText = "0";
    private DateTime? _subscriptionEndDate = DateTime.Today.AddDays(30);
    private Trainer? _selectedTrainer;

    public ClientsPageViewModel(FitnessCenterService service)
    {
        _service = service;
        FilteredClients = new ObservableCollection<Client>(service.Clients);
    }

    public ObservableCollection<Client> AllClients => _service.Clients;
    public ObservableCollection<SubscriptionPlan> Plans => _service.SubscriptionPlans;
    public ObservableCollection<Trainer> Trainers => _service.Trainers;
    public ObservableCollection<Client> FilteredClients { get; }

    public string NavigationInfo
    {
        get => _navigationInfo;
        set => SetProperty(ref _navigationInfo, value);
    }

    public bool ShowNavigationInfo
    {
        get => _showNavigationInfo;
        set => SetProperty(ref _showNavigationInfo, value);
    }

    public string FilterText
    {
        get => _filterText;
        set => SetProperty(ref _filterText, value);
    }

    public Client? SelectedClient
    {
        get => _selectedClient;
        set
        {
            if (SetProperty(ref _selectedClient, value))
            {
                FillFormFromClient(value);
            }
        }
    }

    public string FullName
    {
        get => _fullName;
        set => SetProperty(ref _fullName, value);
    }

    public string Phone
    {
        get => _phone;
        set => SetProperty(ref _phone, value);
    }

    public DateTime? BirthDate
    {
        get => _birthDate;
        set => SetProperty(ref _birthDate, value);
    }

    public SubscriptionPlan? SelectedPlan
    {
        get => _selectedPlan;
        set => SetProperty(ref _selectedPlan, value);
    }

    public string RemainingSessionsText
    {
        get => _remainingSessionsText;
        set => SetProperty(ref _remainingSessionsText, value);
    }

    public DateTime? SubscriptionEndDate
    {
        get => _subscriptionEndDate;
        set => SetProperty(ref _subscriptionEndDate, value);
    }

    public Trainer? SelectedTrainer
    {
        get => _selectedTrainer;
        set => SetProperty(ref _selectedTrainer, value);
    }

    public void ApplyFilter()
    {
        var clients = string.IsNullOrWhiteSpace(FilterText)
            ? AllClients
            : new ObservableCollection<Client>(AllClients.Where(c =>
                c.FullName.Contains(FilterText, StringComparison.OrdinalIgnoreCase)
                || c.Phone.Contains(FilterText, StringComparison.OrdinalIgnoreCase)));

        RefreshFilteredClients(clients);
    }

    public void ResetFilter()
    {
        FilterText = string.Empty;
        RefreshFilteredClients(AllClients);
    }

    public void ClearForm()
    {
        SelectedClient = null;
        FullName = string.Empty;
        Phone = string.Empty;
        BirthDate = DateTime.Today.AddYears(-18);
        SelectedPlan = null;
        RemainingSessionsText = "0";
        SubscriptionEndDate = DateTime.Today.AddDays(30);
        SelectedTrainer = null;
    }

    public int ParseRemainingSessions()
    {
        return int.TryParse(RemainingSessionsText, out var value) ? Math.Max(0, value) : 0;
    }

    public void ApplyInitialNavigationParameter(string? searchQuery)
    {
        if (string.IsNullOrWhiteSpace(searchQuery))
        {
            return;
        }

        FilterText = searchQuery.Trim();
        NavigationInfo = $"Сторінка відкрита з параметром пошуку: {FilterText}";
        ShowNavigationInfo = true;
        ApplyFilter();
        SelectedClient = FilteredClients.FirstOrDefault();
    }

    private void FillFormFromClient(Client? client)
    {
        if (client is null)
        {
            return;
        }

        FullName = client.FullName;
        Phone = client.Phone;
        BirthDate = client.BirthDate;
        SelectedPlan = client.SubscriptionPlan;
        RemainingSessionsText = client.RemainingSessions.ToString();
        SubscriptionEndDate = client.SubscriptionEndDate;
        SelectedTrainer = client.AssignedTrainer;
    }

    private void RefreshFilteredClients(IEnumerable<Client> clients)
    {
        FilteredClients.Clear();
        foreach (var client in clients)
        {
            FilteredClients.Add(client);
        }
    }
}
