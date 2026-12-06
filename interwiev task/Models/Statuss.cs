using System;
using System.Collections.Generic;

namespace interwiev_task.Models;

public partial class Statuss
{
    public int StatusId { get; set; }

    public string? StatusName { get; set; }

    public virtual ICollection<Novbe> Novbes { get; set; } = new List<Novbe>();
}
