using System;
using System.Collections.Generic;

namespace orm1.Models;

public partial class Pilot
{
    public int Id { get; set; }

    public string FullName { get; set; } = null!;
}
