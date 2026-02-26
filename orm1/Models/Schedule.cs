using System;
using System.Collections.Generic;

namespace orm1.Models;

public partial class Schedule
{
    public int Id { get; set; }

    public int CityId { get; set; }

    public int AirplaneId { get; set; }

    public int PilotId { get; set; }

    public string FlightDate { get; set; } = null!;

    public string FlightTime { get; set; } = null!;

    public int Price { get; set; }
}
