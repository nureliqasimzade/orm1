using System;
using System.Collections.Generic;

namespace orm1.Models;

public partial class City
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;
}
