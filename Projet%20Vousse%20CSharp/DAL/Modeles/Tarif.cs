using System;
using System.Collections.Generic;

namespace DAL.Modeles;

public partial class Tarif
{
    public int IdTarif { get; set; }

    public int IdSpectacle { get; set; }

    public string Categorie { get; set; } = null!;

    public double Prix { get; set; }

    public virtual ICollection<Billetterie> Billetteries { get; set; } = new List<Billetterie>();

    public virtual Spectacle IdSpectacleNavigation { get; set; } = null!;
}
