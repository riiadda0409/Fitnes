using System.Collections.ObjectModel;
using Fitnes.Models;
using Fitnes.Services;

namespace Fitnes.ViewModels;

public class StatsPageViewModel : ObservableObject
{
    private readonly FitnessCenterService _service;

    public StatsPageViewModel(FitnessCenterService service)
    {
        _service = service;
    }

    public ObservableCollection<VisitRecord> Visits => _service.Visits;
    public ObservableCollection<PersonalTrainingSession> PersonalSessions => _service.PersonalSessions;
    public string ClientsCount => _service.Clients.Count.ToString();
    public string ActiveCount => _service.ActiveSubscriptionsCount.ToString();
    public string VisitsCount => _service.Visits.Count.ToString();
    public string Revenue => $"{_service.TotalRevenue:C}";
}
