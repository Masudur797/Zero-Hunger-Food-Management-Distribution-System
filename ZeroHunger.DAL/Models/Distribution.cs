using System;
using System.Collections.Generic;

namespace ZeroHunger.DAL.Models;

public partial class Distribution
{
    public int DistributionId { get; set; }

    public int RequestId { get; set; }

    public DateTime DistributionDate { get; set; }

    public string Location { get; set; } = null!;

    public int PeopleServed { get; set; }

    public int QuantityDistributed { get; set; }

    public string? Remarks { get; set; }

    public virtual CollectRequest Request { get; set; } = null!;
}
