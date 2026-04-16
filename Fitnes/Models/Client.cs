using System;

namespace Fitnes.Models;

public class Client : ObservableObject
{
    private string _id = Guid.NewGuid().ToString();
    private string _fullName = string.Empty;
    private string _phone = string.Empty;
    private DateTime _birthDate = DateTime.Today.AddYears(-18);
    private SubscriptionPlan? _subscriptionPlan;
    private int _remainingSessions;
    private DateTime? _subscriptionEndDate;
    private Trainer? _assignedTrainer;

    public string Id
    {
        get => _id;
        set => SetProperty(ref _id, value);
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

    public DateTime BirthDate
    {
        get => _birthDate;
        set => SetProperty(ref _birthDate, value);
    }

    public SubscriptionPlan? SubscriptionPlan
    {
        get => _subscriptionPlan;
        set => SetProperty(ref _subscriptionPlan, value);
    }

    public int RemainingSessions
    {
        get => _remainingSessions;
        set => SetProperty(ref _remainingSessions, value);
    }

    public DateTime? SubscriptionEndDate
    {
        get => _subscriptionEndDate;
        set => SetProperty(ref _subscriptionEndDate, value);
    }

    public Trainer? AssignedTrainer
    {
        get => _assignedTrainer;
        set => SetProperty(ref _assignedTrainer, value);
    }

    public string SubscriptionName => SubscriptionPlan?.Name ?? "Немає";
    public string TrainerName => AssignedTrainer?.FullName ?? "Не призначено";
    public string SessionsInfo => SubscriptionPlan?.IsUnlimited == true ? "Безліміт" : RemainingSessions.ToString();
}
