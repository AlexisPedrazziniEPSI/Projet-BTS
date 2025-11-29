using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DAL.Modeles;

public partial class VousseContext : DbContext
{
    public VousseContext()
    {
    }

    public VousseContext(DbContextOptions<VousseContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Artiste> Artistes { get; set; }

    public virtual DbSet<Billetterie> Billetteries { get; set; }

    public virtual DbSet<Planification> Planifications { get; set; }

    public virtual DbSet<Saison> Saisons { get; set; }

    public virtual DbSet<Soiree> Soirees { get; set; }

    public virtual DbSet<Spectacle> Spectacles { get; set; }

    public virtual DbSet<Tarif> Tarifs { get; set; }

    public virtual DbSet<Theatre> Theatres { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Data Source=Censuré;Initial Catalog=apedrazzini;User ID=apedrazzini;Password=BTSSN2##;Trust Server Certificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Artiste>(entity =>
        {
            entity.HasKey(e => e.IdArtiste).HasName("PK__Artistes__98CBB7BFB024EF9C");

            entity.Property(e => e.IdArtiste).HasColumnName("id_artiste");
            entity.Property(e => e.DescriptionArtiste)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("description_artiste");
            entity.Property(e => e.NomGroupe)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("nom_groupe");

            entity.HasMany(d => d.IdSpectacles).WithMany(p => p.IdArtistes)
                .UsingEntity<Dictionary<string, object>>(
                    "ArtisteSpectacle",
                    r => r.HasOne<Spectacle>().WithMany()
                        .HasForeignKey("IdSpectacle")
                        .HasConstraintName("FK__Artiste_S__id_sp__787EE5A0"),
                    l => l.HasOne<Artiste>().WithMany()
                        .HasForeignKey("IdArtiste")
                        .HasConstraintName("FK__Artiste_S__id_ar__778AC167"),
                    j =>
                    {
                        j.HasKey("IdArtiste", "IdSpectacle").HasName("PK__Artiste___B477797B7B7D2C20");
                        j.ToTable("Artiste_Spectacle");
                        j.IndexerProperty<int>("IdArtiste").HasColumnName("id_artiste");
                        j.IndexerProperty<int>("IdSpectacle").HasColumnName("id_spectacle");
                    });
        });

        modelBuilder.Entity<Billetterie>(entity =>
        {
            entity.HasKey(e => e.IdBillet).HasName("PK__Billette__63FD1C4E7C7A66B1");

            entity.ToTable("Billetterie");

            entity.Property(e => e.IdBillet).HasColumnName("id_billet");
            entity.Property(e => e.AcheteurEmail)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("acheteur_email");
            entity.Property(e => e.AcheteurNom)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("acheteur_nom");
            entity.Property(e => e.DateAchat)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("date_achat");
            entity.Property(e => e.PrixAchat).HasColumnName("PrixAchat");
            entity.Property(e => e.IdPlanification).HasColumnName("id_planification");
            entity.Property(e => e.IdTarif).HasColumnName("id_tarif");
            entity.Property(e => e.Statut)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("statut");

            entity.HasOne(d => d.IdPlanificationNavigation).WithMany(p => p.Billetteries)
                .HasForeignKey(d => d.IdPlanification)
                .HasConstraintName("FK__Billetter__id_pl__02FC7413");

            entity.HasOne(d => d.IdTarifNavigation).WithMany(p => p.Billetteries)
                .HasForeignKey(d => d.IdTarif)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Billetter__id_ta__03F0984C");
        });

        modelBuilder.Entity<Planification>(entity =>
        {
            entity.HasKey(e => e.IdPlanification).HasName("PK__Planific__01D4CF93331DA637");

            entity.ToTable("Planification");

            entity.Property(e => e.IdPlanification).HasColumnName("id_planification");
            entity.Property(e => e.DateHeure).HasColumnName("date_heure");
            entity.Property(e => e.IdSaison).HasColumnName("id_saison");
            entity.Property(e => e.IdSpectacle).HasColumnName("id_spectacle");
            entity.Property(e => e.IdTheatre).HasColumnName("id_theatre");
            entity.Property(e => e.NombrePlaces).HasColumnName("nombre_places");

            entity.HasOne(d => d.IdSaisonNavigation).WithMany(p => p.Planifications)
                .HasForeignKey(d => d.IdSaison)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Planifica__id_sa__70DDC3D8");

            entity.HasOne(d => d.IdSpectacleNavigation).WithMany(p => p.Planifications)
                .HasForeignKey(d => d.IdSpectacle)
                .HasConstraintName("FK__Planifica__id_sp__6FE99F9F");

            entity.HasOne(d => d.IdTheatreNavigation).WithMany(p => p.Planifications)
                .HasForeignKey(d => d.IdTheatre)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Planifica__id_th__71D1E811");
        });

        modelBuilder.Entity<Saison>(entity =>
        {
            entity.HasKey(e => e.IdSaison).HasName("PK__Saisons__59731C63102A4859");

            entity.HasIndex(e => new { e.AnneeDebut, e.AnneeFin }, "UQ_Saison").IsUnique();

            entity.Property(e => e.IdSaison).HasColumnName("id_saison");
            entity.Property(e => e.AnneeDebut).HasColumnName("annee_debut");
            entity.Property(e => e.AnneeFin).HasColumnName("annee_fin");
        });

        modelBuilder.Entity<Soiree>(entity =>
        {
            entity.HasKey(e => e.IdSoiree).HasName("PK__Soiree__2F6416FDAF75907D");

            entity.ToTable("Soiree");

            entity.Property(e => e.IdSoiree).HasColumnName("id_soiree");
            entity.Property(e => e.DescriptionSoiree)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("description_soiree");
            entity.Property(e => e.IdPlanification).HasColumnName("id_planification");
            entity.Property(e => e.Titre)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("titre");

            entity.HasOne(d => d.IdPlanificationNavigation).WithMany(p => p.Soirees)
                .HasForeignKey(d => d.IdPlanification)
                .HasConstraintName("FK__Soiree__id_plani__74AE54BC");
        });

        modelBuilder.Entity<Spectacle>(entity =>
        {
            entity.HasKey(e => e.IdSpectacle).HasName("PK__Spectacl__CBCCEC430D246B15");

            entity.HasIndex(e => e.Titre, "UQ__Spectacl__E53FF96BFBF57D95").IsUnique();

            entity.Property(e => e.IdSpectacle).HasColumnName("id_spectacle");
            entity.Property(e => e.DescriptionSpectacle)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("description_spectacle");
            entity.Property(e => e.Duree).HasColumnName("duree");
            entity.Property(e => e.RestrictionEnfant).HasColumnName("restriction_enfant");
            entity.Property(e => e.Style)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("style");
            entity.Property(e => e.Titre)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("titre");
        });

        modelBuilder.Entity<Tarif>(entity =>
        {
            entity.HasKey(e => e.IdTarif).HasName("PK__Tarifs__C0ECD7770F824908");

            entity.Property(e => e.IdTarif).HasColumnName("id_tarif");
            entity.Property(e => e.Categorie)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("categorie");
            entity.Property(e => e.IdSpectacle).HasColumnName("id_spectacle");
            entity.Property(e => e.Prix).HasColumnName("prix");

            entity.HasOne(d => d.IdSpectacleNavigation).WithMany(p => p.Tarifs)
                .HasForeignKey(d => d.IdSpectacle)
                .HasConstraintName("FK__Tarifs__id_spect__7D439ABD");
        });

        modelBuilder.Entity<Theatre>(entity =>
        {
            entity.HasKey(e => e.IdTheatre).HasName("PK__Theatres__86D4AD30DD264DB4");

            entity.HasIndex(e => e.Nom, "UQ__Theatres__DF90DC2C89E881E6").IsUnique();

            entity.Property(e => e.IdTheatre).HasColumnName("id_theatre");
            entity.Property(e => e.Adresse)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("adresse");
            entity.Property(e => e.Capacite).HasColumnName("capacite");
            entity.Property(e => e.DescriptionTheatre)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("description_theatre");
            entity.Property(e => e.Nom)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("nom");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
