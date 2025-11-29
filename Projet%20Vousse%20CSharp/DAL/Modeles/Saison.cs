using System;
using System.Collections.Generic;

namespace DAL.Modeles;

public partial class Saison
{
    public int IdSaison { get; set; }

    public int AnneeDebut { get; set; }

    public int AnneeFin { get; set; }

    public virtual ICollection<Planification> Planifications { get; set; } = new List<Planification>();
}
