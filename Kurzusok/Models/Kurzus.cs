using System;
using System.Collections.Generic;

namespace Kurzusok.Models;

public partial class Kurzus
{
    public int Id { get; set; }

    public string Cim { get; set; } = null!;

    public string? Leiras { get; set; }

    public double? Ar { get; set; }

    public virtual ICollection<Jelentkezesek> Jelentkezeseks { get; set; } = new List<Jelentkezesek>();
}
