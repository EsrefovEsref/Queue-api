using System;
using System.Collections.Generic;

namespace interwiev_task.Models;

public partial class Novbe
{
    public int NovbeId { get; set; }

    public string NovbeUserName { get; set; } = null!;

    public DateTime NovbeCreatedat { get; set; }

    public int? NovbeStatusId { get; set; }

    public virtual Statuss? NovbeStatus { get; set; }
}
