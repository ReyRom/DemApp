using System;
using System.Collections.Generic;

namespace DemApp.Models;

public partial class PickUpPoint
{
    public int PickUpPointId { get; set; }

    public string Address { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
