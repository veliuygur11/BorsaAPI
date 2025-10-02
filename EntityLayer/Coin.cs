using System;
using System.Collections.Generic;

namespace EntityLayer;

public partial class Coin
{
    public int CoinId { get; set; }

    public string Name { get; set; } = null!;

    public string Symbol { get; set; } = null!;
}
