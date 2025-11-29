using System;
using System.Collections.Generic;

namespace DAL.Modeles;

public partial class Soiree
{
    public int IdSoiree { get; set; }

    public int IdPlanification { get; set; }

    public string? Titre { get; set; }

    public string? DescriptionSoiree { get; set; }

    public virtual Planification IdPlanificationNavigation { get; set; } = null!;
}
