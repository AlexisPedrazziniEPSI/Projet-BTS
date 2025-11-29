using System;
using System.Collections.Generic;

namespace DAL.Modeles;

public partial class Artiste
{
    public int IdArtiste { get; set; }

    public string NomGroupe { get; set; } = null!;

    public string? DescriptionArtiste { get; set; }

    public virtual ICollection<Spectacle> IdSpectacles { get; set; } = new List<Spectacle>();
}
