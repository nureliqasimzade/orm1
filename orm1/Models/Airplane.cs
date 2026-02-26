using System;
using System.Collections.Generic;

namespace orm1.Models;

public partial class Airplane
{
    public int Id { get; set; }

    public string Model { get; set; } = null!;
}
