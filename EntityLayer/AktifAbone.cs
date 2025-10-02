using System;
using System.Collections.Generic;

namespace EntityLayer;

public partial class AktifAbone
{
    public int AboneId { get; set; }

    public int Uid { get; set; }

    public int Aid { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public int Times { get; set; }
}
