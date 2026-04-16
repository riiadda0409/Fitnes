using System;

namespace Fitnes.Models;

public class VisitRecord
{
    public required string ClientName { get; set; }
    public required string ClientPhone { get; set; }
    public DateTime CheckInDateTime { get; set; }
    public bool SessionDebited { get; set; }
}
