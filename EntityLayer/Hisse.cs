using System;
using System.Collections.Generic;

namespace EntityLayer;

public partial class Hisse
{
    public int HisseId { get; set; }

    public string Symbol { get; set; } = null!;

    public string Name { get; set; } = null!;
}
