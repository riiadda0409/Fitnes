using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using Fitnes.Models;

namespace Fitnes.Services;

public class FitnessCenterService
{
    private readonly string _storagePath;

    public ObservableCollection<Client> Clients { get; } = new();
    public ObservableCollection<Trainer> Trainers { get; } = new();
    public ObservableCollection<SubscriptionPlan> SubscriptionPlans { get; } = new();
    public ObservableCollection<VisitRecord> Visits { get; } = new();
    public ObservableCollection<PersonalTrainingSession> PersonalSessions { get; } = new();

    public FitnessCenterService()
    {
        var appDataPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "FitnesCenter");
        Directory.CreateDirectory(appDataPath);
        _storagePath = Path.Combine(appDataPath, "fitness-data.json");

        Load();
    }

    public SubscriptionStatus GetSubscriptionStatus(Client client)
    {
        if (client.SubscriptionPlan is null || client.SubscriptionEndDate is null)
        {
            return SubscriptionStatus.Missing;
        }

        if (client.SubscriptionEndDate.Value.Date < DateTime.Today)
        {
            return SubscriptionStatus.Expired;
        }

        if (!client.SubscriptionPlan.IsUnlimited && client.RemainingSessions <= 0)
        {
            return SubscriptionStatus.SessionsEnded;
        }

        return SubscriptionStatus.Active;
    }

    public string GetSubscriptionStatusText(Client client) => GetSubscriptionStatus(client) switch
    {
        SubscriptionStatus.Active => "Активний",
        SubscriptionStatus.Expired => "Протермінований",
        SubscriptionStatus.SessionsEnded => "Закінчилися заняття",
        _ => "Немає абонемента"
    };

    public void AddClient(Client client, SubscriptionPlan? plan)
    {
        if (plan is not null)
        {
            SellSubscription(client, plan);
        }

        Clients.Add(client);
        Save();
    }

    public void UpdateClient(Client client, SubscriptionPlan? plan)
    {
        client.SubscriptionPlan = plan;
        if (plan is null)
        {
            client.SubscriptionEndDate = null;
            client.RemainingSessions = 0;
        }
        else if (client.SubscriptionEndDate is null)
        {
            client.SubscriptionEndDate = DateTime.Today.AddDays(plan.DurationDays);
            client.RemainingSessions = plan.IsUnlimited ? 0 : Math.Max(client.RemainingSessions, plan.SessionsCount);
        }

        Save();
    }

    public void DeleteClient(Client client)
    {
        Clients.Remove(client);
        Save();
    }

    public bool TryCheckIn(Client client)
    {
        var status = GetSubscriptionStatus(client);
        if (status != SubscriptionStatus.Active)
        {
            Visits.Add(new VisitRecord
            {
                ClientName = client.FullName,
                ClientPhone = client.Phone,
                CheckInDateTime = DateTime.Now,
                SessionDebited = false
            });
            Save();
            return false;
        }

        var debited = !client.SubscriptionPlan!.IsUnlimited;
        if (debited)
        {
            client.RemainingSessions--;
        }

        Visits.Add(new VisitRecord
        {
            ClientName = client.FullName,
            ClientPhone = client.Phone,
            CheckInDateTime = DateTime.Now,
            SessionDebited = debited
        });
        Save();
        return true;
    }

    public void SellSubscription(Client client, SubscriptionPlan plan)
    {
        client.SubscriptionPlan = plan;
        client.SubscriptionEndDate = DateTime.Today.AddDays(plan.DurationDays);
        client.RemainingSessions = plan.IsUnlimited ? 0 : plan.SessionsCount;
    }

    public void SchedulePersonalSession(Client client, Trainer trainer, DateTime dateTime)
    {
        client.AssignedTrainer = trainer;
        PersonalSessions.Add(new PersonalTrainingSession
        {
            ClientName = client.FullName,
            TrainerName = trainer.FullName,
            ScheduledAt = dateTime
        });
        Save();
    }

    public void AddTrainer(Trainer trainer)
    {
        Trainers.Add(trainer);
        Save();
    }

    public void DeleteTrainer(Trainer trainer)
    {
        Trainers.Remove(trainer);
        foreach (var client in Clients.Where(c => c.AssignedTrainer?.Id == trainer.Id))
        {
            client.AssignedTrainer = null;
        }

        Save();
    }

    public void AddSubscriptionPlan(SubscriptionPlan plan)
    {
        SubscriptionPlans.Add(plan);
        Save();
    }

    public void DeleteSubscriptionPlan(SubscriptionPlan plan)
    {
        SubscriptionPlans.Remove(plan);
        foreach (var client in Clients.Where(c => c.SubscriptionPlan?.Id == plan.Id))
        {
            client.SubscriptionPlan = null;
            client.SubscriptionEndDate = null;
            client.RemainingSessions = 0;
        }

        Save();
    }

    public decimal TotalRevenue => Clients
        .Where(c => c.SubscriptionPlan is not null)
        .Sum(c => c.SubscriptionPlan!.Price);

    public int ActiveSubscriptionsCount => Clients.Count(c => GetSubscriptionStatus(c) == SubscriptionStatus.Active);
    public int ExpiredSubscriptionsCount => Clients.Count(c => GetSubscriptionStatus(c) == SubscriptionStatus.Expired);

    private void Load()
    {
        if (!File.Exists(_storagePath))
        {
            SeedData();
            Save();
            return;
        }

        var json = File.ReadAllText(_storagePath);
        var data = JsonSerializer.Deserialize<StorageModel>(json);
        if (data is null)
        {
            SeedData();
            Save();
            return;
        }

        SubscriptionPlans.Clear();
        Trainers.Clear();
        Clients.Clear();
        Visits.Clear();
        PersonalSessions.Clear();

        foreach (var plan in data.SubscriptionPlans)
        {
            SubscriptionPlans.Add(plan);
        }

        foreach (var trainer in data.Trainers)
        {
            Trainers.Add(trainer);
        }

        foreach (var clientDto in data.Clients)
        {
            var client = new Client
            {
                Id = clientDto.Id,
                FullName = clientDto.FullName,
                Phone = clientDto.Phone,
                BirthDate = clientDto.BirthDate,
                RemainingSessions = clientDto.RemainingSessions,
                SubscriptionEndDate = clientDto.SubscriptionEndDate,
                SubscriptionPlan = SubscriptionPlans.FirstOrDefault(p => p.Id == clientDto.SubscriptionPlanId),
                AssignedTrainer = Trainers.FirstOrDefault(t => t.Id == clientDto.AssignedTrainerId)
            };
            Clients.Add(client);
        }

        foreach (var visit in data.Visits)
        {
            Visits.Add(visit);
        }

        foreach (var session in data.PersonalSessions)
        {
            PersonalSessions.Add(session);
        }
    }

    public void Save()
    {
        var data = new StorageModel
        {
            SubscriptionPlans = SubscriptionPlans.ToList(),
            Trainers = Trainers.ToList(),
            Visits = Visits.ToList(),
            PersonalSessions = PersonalSessions.ToList(),
            Clients = Clients.Select(c => new ClientStorageModel
            {
                Id = c.Id,
                FullName = c.FullName,
                Phone = c.Phone,
                BirthDate = c.BirthDate,
                RemainingSessions = c.RemainingSessions,
                SubscriptionEndDate = c.SubscriptionEndDate,
                SubscriptionPlanId = c.SubscriptionPlan?.Id,
                AssignedTrainerId = c.AssignedTrainer?.Id
            }).ToList()
        };

        var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_storagePath, json);
    }

    private void SeedData()
    {
        SubscriptionPlans.Add(new SubscriptionPlan
        {
            Name = "8 занять / 30 днів",
            IsUnlimited = false,
            SessionsCount = 8,
            Price = 1200,
            DurationDays = 30
        });
        SubscriptionPlans.Add(new SubscriptionPlan
        {
            Name = "Безліміт / 30 днів",
            IsUnlimited = true,
            SessionsCount = 0,
            Price = 1800,
            DurationDays = 30
        });

        Trainers.Add(new Trainer
        {
            FullName = "Ольга Мельник",
            Specialization = "Функціональні тренування",
            PersonalTrainingPrice = 500
        });
        Trainers.Add(new Trainer
        {
            FullName = "Ігор Дмитренко",
            Specialization = "Реабілітація",
            PersonalTrainingPrice = 600
        });
    }

    private class StorageModel
    {
        public List<ClientStorageModel> Clients { get; set; } = [];
        public List<Trainer> Trainers { get; set; } = [];
        public List<SubscriptionPlan> SubscriptionPlans { get; set; } = [];
        public List<VisitRecord> Visits { get; set; } = [];
        public List<PersonalTrainingSession> PersonalSessions { get; set; } = [];
    }

    private class ClientStorageModel
    {
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }
        public int RemainingSessions { get; set; }
        public DateTime? SubscriptionEndDate { get; set; }
        public string? SubscriptionPlanId { get; set; }
        public string? AssignedTrainerId { get; set; }
    }
}
