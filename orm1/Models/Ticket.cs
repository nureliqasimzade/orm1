using System;
using System.Collections.Generic;

namespace orm1.Models;

public partial class Ticket
{
    public int Id { get; set; }

    public int ScheduleId { get; set; }

    public string PurchaseDate { get; set; } = null!;
}
