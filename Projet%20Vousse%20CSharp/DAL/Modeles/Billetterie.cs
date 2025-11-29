using System;
using System.Collections.Generic;

namespace DAL.Modeles;

public partial class Billetterie
{
    public int IdBillet { get; set; }

    public int IdPlanification { get; set; }

    public int IdTarif { get; set; }
    
    public int PrixAchat { get; set; }

    public string AcheteurNom { get; set; } = null!;

    public string AcheteurEmail { get; set; } = null!;

    public DateTime? DateAchat { get; set; }

    public string Statut { get; set; } = null!;

    public virtual Planification IdPlanificationNavigation { get; set; } = null!;

    public virtual Tarif IdTarifNavigation { get; set; } = null!;
}
