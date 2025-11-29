using System;
using System.Collections.Generic;

namespace DAL.Modeles;

public partial class Spectacle
{
    public int IdSpectacle { get; set; }

    public string Titre { get; set; } = null!;

    public string? DescriptionSpectacle { get; set; }

    public TimeOnly Duree { get; set; }

    public string Style { get; set; } = null!;

    public bool RestrictionEnfant { get; set; }

    public virtual ICollection<Planification> Planifications { get; set; } = new List<Planification>();

    public virtual ICollection<Tarif> Tarifs { get; set; } = new List<Tarif>();

    public virtual ICollection<Artiste> IdArtistes { get; set; } = new List<Artiste>();
}
