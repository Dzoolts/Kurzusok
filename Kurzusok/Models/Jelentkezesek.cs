using System;
using System.Collections.Generic;

namespace Kurzusok.Models;

public partial class Jelentkezesek
{
    public int Id { get; set; }

    public int HallgatoId { get; set; }

    public int KurzusId { get; set; }

    public DateOnly? JelentkezesDatuma { get; set; }

    public virtual Hallgatok Hallgato { get; set; } = null!;

    public virtual Kurzus Kurzus { get; set; } = null!;
}
