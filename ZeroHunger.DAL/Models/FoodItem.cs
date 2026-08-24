using System;
using System.Collections.Generic;

namespace ZeroHunger.DAL.Models;

public partial class FoodItem
{
    public int FoodItemId { get; set; }

    public int RequestId { get; set; }

    public string FoodName { get; set; } = null!;

    public int Quantity { get; set; }

    public string Unit { get; set; } = null!;

    public virtual CollectRequest Request { get; set; } = null!;
}
