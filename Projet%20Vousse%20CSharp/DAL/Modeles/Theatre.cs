using System;
using System.Collections.Generic;

namespace DAL.Modeles;

public partial class Theatre
{
    public int IdTheatre { get; set; }

    public string Nom { get; set; } = null!;

    public string Adresse { get; set; } = null!;

    public int Capacite { get; set; }

    public string? DescriptionTheatre { get; set; }

    public virtual ICollection<Planification> Planifications { get; set; } = new List<Planification>();
}
