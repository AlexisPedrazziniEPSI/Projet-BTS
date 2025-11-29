using System;
using System.Collections.Generic;

namespace DAL.Modeles;

public partial class Planification
{
    public int IdPlanification { get; set; }

    public int IdSpectacle { get; set; }

    public int IdSaison { get; set; }

    public int IdTheatre { get; set; }

    public DateTime DateHeure { get; set; }

    public int NombrePlaces { get; set; }

    public virtual ICollection<Billetterie> Billetteries { get; set; } = new List<Billetterie>();

    public virtual Saison IdSaisonNavigation { get; set; } = null!;

    public virtual Spectacle IdSpectacleNavigation { get; set; } = null!;

    public virtual Theatre IdTheatreNavigation { get; set; } = null!;

    public virtual ICollection<Soiree> Soirees { get; set; } = new List<Soiree>();
}
