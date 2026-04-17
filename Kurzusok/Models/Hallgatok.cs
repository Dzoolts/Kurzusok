using System;
using System.Collections.Generic;

namespace Kurzusok.Models;

public partial class Hallgatok
{
    public int Id { get; set; }

    public string Nev { get; set; } = null!;

    public string Email { get; set; } = null!;

    public DateOnly? SzuletesiDatum { get; set; }

    public virtual ICollection<Jelentkezesek> Jelentkezeseks { get; set; } = new List<Jelentkezesek>();
}
