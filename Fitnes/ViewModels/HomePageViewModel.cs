using System;
using System.Collections.ObjectModel;
using System.Linq;
using Fitnes.Models;
using Fitnes.Services;

namespace Fitnes.ViewModels;

public class HomePageViewModel : ObservableObject
{
    private readonly FitnessCenterService _service;
    private string _newClientFullName = string.Empty;
    private string _newClientPhone = string.Empty;
    private DateTime? _newClientBirthDate = DateTime.Today.AddYears(-18);
    private SubscriptionPlan? _selectedPlan;
    private string _searchQuery = string.Empty;
    private string _checkInResult = string.Empty;
    private Client? _selectedClientForSession;
    private Trainer? _selectedTrainer;
    private DateTime? _sessionDate = DateTime.Today;
    private string? _selectedSessionTime = "18:00";
    private string _lastCreatedClientPhone = string.Empty;

    public HomePageViewModel(FitnessCenterService service)
    {
        _service = service;
        SessionTimes = new ObservableCollection<string>
        {
            "08:00", "10:00", "12:00", "14:00", "16:00", "18:00", "20:00"
        };
        SelectedPlan = service.SubscriptionPlans.FirstOrDefault();
        SelectedSessionTime = SessionTimes.LastOrDefault();
    }

    public ObservableCollection<SubscriptionPlan> Plans => _service.SubscriptionPlans;
    public ObservableCollection<Client> Clients => _service.Clients;
    public ObservableCollection<Trainer> Trainers => _service.Trainers;
    public ObservableCollection<string> SessionTimes { get; }

    public string NewClientFullName
    {
        get => _newClientFullName;
        set => SetProperty(ref _newClientFullName, value);
    }

    public string NewClientPhone
    {
        get => _newClientPhone;
        set => SetProperty(ref _newClientPhone, value);
    }

    public DateTime? NewClientBirthDate
    {
        get => _newClientBirthDate;
        set => SetProperty(ref _newClientBirthDate, value);
    }

    public SubscriptionPlan? SelectedPlan
    {
        get => _selectedPlan;
        set => SetProperty(ref _selectedPlan, value);
    }

    public string SearchQuery
    {
        get => _searchQuery;
        set => SetProperty(ref _searchQuery, value);
    }

    public string CheckInResult
    {
        get => _checkInResult;
        set => SetProperty(ref _checkInResult, value);
    }

    public Client? SelectedClientForSession
    {
        get => _selectedClientForSession;
        set => SetProperty(ref _selectedClientForSession, value);
    }

    public Trainer? SelectedTrainer
    {
        get => _selectedTrainer;
        set => SetProperty(ref _selectedTrainer, value);
    }

    public DateTime? SessionDate
    {
        get => _sessionDate;
        set => SetProperty(ref _sessionDate, value);
    }

    public string? SelectedSessionTime
    {
        get => _selectedSessionTime;
        set => SetProperty(ref _selectedSessionTime, value);
    }

    public string LastCreatedClientPhone
    {
        get => _lastCreatedClientPhone;
        set => SetProperty(ref _lastCreatedClientPhone, value);
    }

    public void ResetClientForm()
    {
        NewClientFullName = string.Empty;
        NewClientPhone = string.Empty;
        NewClientBirthDate = DateTime.Today.AddYears(-18);
        SelectedPlan = Plans.FirstOrDefault();
    }
}
