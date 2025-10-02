using System;
using System.Collections.Generic;

namespace EntityLayer;

public partial class AbonelikPlan
{
    public int AbonePlanId { get; set; }

    public string Name { get; set; } = null!;

    public double Price { get; set; }

    public string Durationmonths { get; set; } = null!;
}
