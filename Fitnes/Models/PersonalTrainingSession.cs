using System;

namespace Fitnes.Models;

public class PersonalTrainingSession
{
    public required string ClientName { get; set; }
    public required string TrainerName { get; set; }
    public DateTime ScheduledAt { get; set; }
}
