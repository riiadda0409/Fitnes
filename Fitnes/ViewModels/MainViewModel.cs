using Fitnes.Models;
using Fitnes.Services;

namespace Fitnes.ViewModels;

public class MainViewModel : ObservableObject
{
    private readonly FitnessCenterService _service;
    private string _currentRole = "Reception admin";

    public MainViewModel(FitnessCenterService service)
    {
        _service = service;
    }

    public string CurrentRole
    {
        get => _currentRole;
        set => SetProperty(ref _currentRole, value);
    }

    public FitnessCenterService Service => _service;
}
