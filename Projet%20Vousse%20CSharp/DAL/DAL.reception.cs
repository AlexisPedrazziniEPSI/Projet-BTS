using DAL.Modeles;
using Microsoft.EntityFrameworkCore;

namespace DAL
{
    public class Reception
    {
        private readonly VousseContext _context;
        public Reception()
        {
            _context = new VousseContext();
        }
        // j'ai oublié pourquoi j'ai remasterisé le to int mais ça fait le café
        public int toInt(string text)
        {
            if (string.IsNullOrWhiteSpace(text) || !text.Any(char.IsDigit))
            {
                throw new ArgumentException("Le texte doit contenir des chiffres");
            }

            // retire les espaces dans le texte
            text = text.Trim();

            if (!text.Any(char.IsDigit))
            {
                throw new ArgumentException("Le texte doit contenir des chiffres");
            }

            // Essayer de convertir en entier
            if (int.TryParse(text, out int result))
            {
                return result;
            }
            else
            {
                throw new FormatException($"Le texte '{text}' ne peut pas être converti en entier");
            }
        }
        public async Task ajoutPlanif(string[] data)
        {
            if (data == null || data.Length < 1)
            {
                throw new ArgumentNullException(nameof(data), "Les données sont manquantes ou insuffisantes");
            }

            _ = await Task.Run(() =>
            {
                List<int> idPlanifications = new();

                for (int i = 0; i < data.Length; i++)
                {
                    // Une instance de DB par ligne
                    using (var _context = new VousseContext())
                    {
                        if (data[i].Split(";")[0] == "saison")
                        {
                            continue;
                        }

                        if (data[i].Split(";")[1] == "titre")
                        {
                            continue;
                        }

                        try
                        {
                            #region saison
                            // Création d'une nouvelle instance pour chaque itération
                            int anneeDebut = toInt(data[i].Split(';')[0].Split("-")[0].Trim('"', ' '));
                            int anneeFin = toInt(data[i].Split(';')[0].Split("-")[1]);

                            if (anneeDebut <= 2000)
                            {
                                throw new InvalidOperationException($"Erreur: L'année de début ({anneeDebut}) doit être strictement supérieure à 2000.");
                            }

                            // Vérifier si la saison existe déjà
                            var saison = _context.Saisons
                                .AsNoTracking()
                                .FirstOrDefault(s => s.AnneeDebut == anneeDebut && s.AnneeFin == anneeFin);

                            if (saison == null)
                            {
                                // Créer une nouvelle saison si elle n'existe pas
                                saison = new Saison
                                {
                                    AnneeDebut = anneeDebut,
                                    AnneeFin = anneeFin
                                };
                                _context.Saisons.Add(saison);
                                _context.SaveChanges();
                            }
                            int idSaison = saison.IdSaison;
                            #endregion

                            #region spectacle
                            var titre = data[0].Split(';')[1];
                            if (string.IsNullOrWhiteSpace(titre) || titre == "titre" || titre == "")
                            {
                                throw new InvalidOperationException("Erreur: Le titre du spectacle ne peut pas être vide.");
                            }
                            var description = data[0].Split(';')[2];

                            // Vérifier si le spectacle existe déjà
                            var spectacle = _context.Spectacles
                                .AsNoTracking()
                                .FirstOrDefault(s => s.Titre == titre && s.DescriptionSpectacle == description);
                            if (spectacle == null)
                            {
                                // Créer un nouveau spectacle s'il n'existe pas
                                spectacle = new Spectacle
                                {
                                    Titre = titre,
                                    DescriptionSpectacle = description
                                };

                                try
                                {
                                    string style = data[i].Split(';')[6];
                                    if (!new[] { "Danse", "Theatre", "Creation", "Appel_a_Participation", "Projection" }.Contains(style))
                                    {
                                        if (new[] { "danse", "théatre", "creation", "appel à participer", "projection" }.Contains(style))
                                        {
                                            // on corrige le style avec le bon format
                                            string corriger = style switch
                                            {
                                                "danse" => "Danse",
                                                "théatre" => "Theatre",
                                                "creation" => "Creation",
                                                "appel à participer" => "Appel_a_Participation",
                                                "projection" => "Projection",
                                                // On sait jamais (surtout rajouté pour ne pas avoir de warning)
                                                _ => throw new InvalidOperationException($"Erreur: Le style ({style}) est invalide.\n Data entrée : {data[i].Split(';')[6]} \n Format valide : 'Danse' | 'Theatre' | 'Creation' | 'Appel_a_Participation'")
                                            };
                                            style = corriger;
                                        }
                                        else
                                        {
                                            throw new InvalidOperationException($"Erreur: Le style ({style}) est invalide.\n Data entrée : {data[i].Split(';')[6]} \n Format valide : 'Danse' |");
                                        }
                                    }
                                    spectacle.Style = style;
                                    TimeSpan dureeTimeSpan;
                                    if (int.TryParse(data[i].Split(';')[7], out int minutes))
                                    {
                                        dureeTimeSpan = TimeSpan.FromMinutes(minutes);
                                    }
                                    else
                                    {
                                        throw new FormatException($"Erreur: La durée ({data[i].Split(';')[7]}) n'est pas valide.\n Data entrée : {data[i].Split(';')[7]}\n la durée doit être exprimé en minutes ex : 90 pour 1h30");
                                    }

                                    if (dureeTimeSpan <= TimeSpan.Zero)
                                    {
                                        throw new InvalidOperationException($"Erreur: La durée ({dureeTimeSpan}) doit être supérieure à zéro.\n Data entrée : {data[i].Split(';')[7]}");
                                    }

                                    // D'abord on à converti en TimeSpan, puis on vérifie si elle est inférieure ou égale à 5h
                                    spectacle.Duree = TimeOnly.FromTimeSpan(new TimeSpan(dureeTimeSpan.Ticks % TimeSpan.FromHours(5).Ticks));

                                    if (spectacle.Duree == new TimeOnly(0, 0, 0))
                                    {
                                        throw new InvalidOperationException($"Erreur: La durée ({dureeTimeSpan}) doit être supérieure à zéro.\n Data entrée : {data[i].Split(';')[7]}");
                                    }
                                }
                                catch (Exception ex)
                                {
                                    throw new InvalidOperationException($"Erreur lors du traitement du type de spectacle / la durée : {ex}");
                                }

                                // si "0" = false, "1" = true
                                spectacle.RestrictionEnfant = data[i].Split(';')[16].Trim('"', ' ') == "1" ? true : false;
                                _context.Spectacles.Add(spectacle);
                                _context.SaveChanges();
                            }
                            else // voir si un spectacle du même nom ce produit le même jour
                            {
                                // je ne le fait que ici vu c'est le point principale avec les dates qui permet d'éviter les doublons
                                DateTime dateEtHeure = DateTime.Parse(data[i].Split(';')[11]);
                                var planificationExistante = _context.Planifications
                                    .AsNoTracking()
                                    .FirstOrDefault(p => p.IdSpectacle == spectacle.IdSpectacle && p.DateHeure.Date == dateEtHeure.Date);
                                // on vérifie si il y à une planification existante le même jour
                                if (planificationExistante != null)
                                {
                                    // Si une planification existe déjà pour le même spectacle le même jour, on ignore la ligne
                                    // En raison que c'est un duplicat
                                    continue;
                                }
                                else // crée le spectacle
                                {
                                    spectacle = new Spectacle
                                    {
                                        Titre = titre,
                                        DescriptionSpectacle = description
                                    };

                                    try
                                    {
                                        string style = data[i].Split(';')[6];
                                        if (!new[] { "Danse", "Theatre", "Creation", "Appel_a_Participation", "Projection" }.Contains(style))
                                        {
                                            if (new[] { "danse", "théatre", "creation", "appel à participer", "projection" }.Contains(style))
                                            {
                                                // on corrige le style avec le bon format
                                                string corriger = style switch
                                                {
                                                    "danse" => "Danse",
                                                    "théatre" => "Theatre",
                                                    "creation" => "Creation",
                                                    "appel à participer" => "Appel_a_Participation",
                                                    "projection" => "Projection",
                                                    // On sait jamais (surtout rajouté pour ne pas avoir de warning)
                                                    _ => throw new InvalidOperationException($"Erreur: Le style ({style}) est invalide.\n Data entrée : {data[i].Split(';')[6]} \n Format valide : 'Danse' | 'Theatre' | 'Creation' | 'Appel_a_Participation'")
                                                };
                                                style = corriger;
                                            }
                                            else
                                            {
                                                throw new InvalidOperationException($"Erreur: Le style ({style}) est invalide.\n Data entrée : {data[i].Split(';')[6]} \n Format valide : 'Danse' |");
                                            }
                                        }
                                        spectacle.Style = style;
                                        // int to minute
                                        TimeSpan dureeTimeSpan;
                                        if (int.TryParse(data[i].Split(';')[7], out int minutes))
                                        {
                                            dureeTimeSpan = TimeSpan.FromMinutes(minutes);
                                        }
                                        else
                                        {
                                            throw new FormatException($"Erreur: La durée ({data[i].Split(';')[7]}) n'est pas valide.\n Data entrée : {data[i].Split(';')[7]}\n la durée doit être exprimé en minutes ex : 90 pour 1h30");
                                        }

                                        if (dureeTimeSpan <= TimeSpan.Zero)
                                        {
                                            throw new InvalidOperationException($"Erreur: La durée ({dureeTimeSpan}) doit être supérieure à zéro.\n Data entrée : {data[i].Split(';')[7]}");
                                        }

                                        // D'abord on à converti en TimeSpan, puis on vérifie si elle est inférieure ou égale à 5h
                                        spectacle.Duree = TimeOnly.FromTimeSpan(new TimeSpan(dureeTimeSpan.Ticks % TimeSpan.FromHours(5).Ticks));

                                        if (spectacle.Duree == new TimeOnly(0, 0, 0))
                                        {
                                            throw new InvalidOperationException($"Erreur: La durée ({dureeTimeSpan}) doit être supérieure à zéro.\n Data entrée : {data[i].Split(';')[7]}");
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        throw new InvalidOperationException($"Erreur lors du traitement du type de spectacle / la durée : {ex}");
                                    }
                                }
                            }
                            int idSpectacle = spectacle.IdSpectacle;
                            if (idSpectacle == 0)
                            {
                                // si l'id de spectacle est 0, c'est qu'il n'a pas été créé (sans doute a cause de l'anti-doublure préfait), donc on va le chercher
                                spectacle = _context.Spectacles
                                    .AsNoTracking()
                                    .FirstOrDefault(s => s.Titre == titre && s.DescriptionSpectacle == description);
                                if (spectacle != null)
                                {
                                     idSpectacle = spectacle.IdSpectacle;
                                }
                                else                                 {
                                    throw new InvalidOperationException($"Erreur: Le spectacle ({titre}) n'a pas pu être trouvé après sa création.\n Veuillez contacter le support.");
                                }
                            }
                            #endregion

                            #region theatre
                            string nomTheatre = data[i].Split(';')[12];
                            string adresseTheatre = "18 Rue Colbert, 44000 Nantes";

                            var theatre = _context.Theatres
                                .AsNoTracking()
                                .FirstOrDefault(t => t.Nom == nomTheatre && t.Adresse == adresseTheatre);

                            if (theatre == null)
                            {
                                theatre = new Theatre
                                {
                                    Nom = nomTheatre,
                                    Adresse = adresseTheatre,
                                    Capacite = 200
                                };
                                _context.Theatres.Add(theatre);
                                _context.SaveChanges();
                            }
                            int idTheatre = theatre.IdTheatre;
                            #endregion

                            #region tarifs
                            // Tarif normal
                            string categorie = "tarif_normal";
                            double prix = toInt(data[i].Split(';')[8]);

                            var tarif = _context.Tarifs
                                .AsNoTracking()
                                .FirstOrDefault(t => t.Categorie == categorie && Math.Abs(t.Prix - prix) < 0.001 && t.IdSpectacle == idSpectacle);

                            string logpath = Path.Combine(Directory.GetCurrentDirectory(), "log.txt");
                            using (StreamWriter sw = new StreamWriter(logpath, true))
                            {
                                sw.WriteLine($"id spectacle : {idSpectacle}");
                            }

                            if (tarif == null)
                            {
                                tarif = new Tarif
                                {
                                    Categorie = categorie,
                                    Prix = prix,
                                    IdSpectacle = idSpectacle
                                };
                                _context.Tarifs.Add(tarif);
                                _context.SaveChanges();
                            }

                            // Tarif réduit
                            categorie = "tarif_reduit";
                            prix = toInt(data[i].Split(';')[9]);

                            var tarifReduit = _context.Tarifs
                                .AsNoTracking()
                                .FirstOrDefault(t => t.Categorie == categorie && Math.Abs(t.Prix - prix) < 0.001 && t.IdSpectacle == idSpectacle);

                            if (tarifReduit == null)
                            {
                                tarifReduit = new Tarif
                                {
                                    Categorie = categorie,
                                    Prix = prix,
                                    IdSpectacle = idSpectacle
                                };
                                _context.Tarifs.Add(tarifReduit);
                                _context.SaveChanges();
                            }

                            // Tarif enfant
                            categorie = "tarif_enfant";
                            prix = toInt(data[i].Split(';')[10]);

                            var tarifEnfant = _context.Tarifs
                                .AsNoTracking()
                                .FirstOrDefault(t => t.Categorie == categorie && Math.Abs(t.Prix - prix) < 0.001 && t.IdSpectacle == idSpectacle);

                            if (tarifEnfant == null)
                            {
                                tarifEnfant = new Tarif
                                {
                                    Categorie = categorie,
                                    Prix = prix,
                                    IdSpectacle = idSpectacle
                                };
                                _context.Tarifs.Add(tarifEnfant);
                                _context.SaveChanges();
                            }
                            #endregion

                            #region planification
                            DateTime dateHeure = DateTime.Parse(data[i].Split(';')[11]);
                            // Vérifier que dateHeure sois valide
                            if (dateHeure == default(DateTime))
                            {
                                throw new InvalidOperationException($"Erreur: La date et l'heure ({data[i].Split(';')[11]}) ne sont pas valides.");
                            }

                            var planification = _context.Planifications
                                .AsNoTracking()
                                .FirstOrDefault(p =>
                                    p.IdSpectacle == idSpectacle &&
                                    p.IdSaison == idSaison &&
                                    p.IdTheatre == idTheatre &&
                                    p.DateHeure == dateHeure);

                            if (planification == null)
                            {
                                planification = new Planification
                                {
                                    IdSpectacle = idSpectacle,
                                    IdSaison = idSaison,
                                    IdTheatre = idTheatre,
                                    DateHeure = dateHeure,
                                    NombrePlaces = theatre.Capacite
                                };
                                _context.Planifications.Add(planification);
                                _context.SaveChanges();
                            }
                            int idPlanification = planification.IdPlanification;
                            idPlanifications.Add(idPlanification);
                            #endregion

                            #region soirées
                            List<Soiree> soirees = new List<Soiree>();

                            // Première soirée
                            string titreSoiree = data[i].Split(';')[13];
                            if (!string.IsNullOrEmpty(titreSoiree))
                            {
                                var soiree = _context.Soirees
                                    .AsNoTracking()
                                    .FirstOrDefault(s => s.Titre == titreSoiree && s.IdPlanification == idPlanification);

                                if (soiree == null)
                                {
                                    soiree = new Soiree
                                    {
                                        Titre = titreSoiree,
                                        DescriptionSoiree = "",
                                        IdPlanification = idPlanification
                                    };
                                    _context.Soirees.Add(soiree);
                                    _context.SaveChanges();
                                }
                                soirees.Add(soiree);
                            }

                            // Deuxième soirée
                            titreSoiree = data[i].Split(';')[14];
                            if (!string.IsNullOrEmpty(titreSoiree))
                            {
                                var soiree = _context.Soirees
                                    .AsNoTracking()
                                    .FirstOrDefault(s => s.Titre == titreSoiree && s.IdPlanification == idPlanification);

                                if (soiree == null)
                                {
                                    soiree = new Soiree
                                    {
                                        Titre = titreSoiree,
                                        DescriptionSoiree = "",
                                        IdPlanification = idPlanification
                                    };
                                    _context.Soirees.Add(soiree);
                                    _context.SaveChanges();
                                }
                                soirees.Add(soiree);
                            }

                            // Troisième soirée
                            titreSoiree = data[i].Split(';')[15];
                            if (!string.IsNullOrEmpty(titreSoiree))
                            {
                                var soiree = _context.Soirees
                                    .AsNoTracking()
                                    .FirstOrDefault(s => s.Titre == titreSoiree && s.IdPlanification == idPlanification);

                                if (soiree == null)
                                {
                                    soiree = new Soiree
                                    {
                                        Titre = titreSoiree,
                                        DescriptionSoiree = "",
                                        IdPlanification = idPlanification
                                    };
                                    _context.Soirees.Add(soiree);
                                    _context.SaveChanges();
                                }
                                soirees.Add(soiree);
                            }
                            #endregion

                            #region artistes
                            List<Artiste> artistes = new List<Artiste>();

                            // Premier artiste
                            string nomGroupe = data[i].Split(';')[3];
                            if (!string.IsNullOrEmpty(nomGroupe))
                            {
                                var artiste = _context.Artistes
                                    .AsNoTracking()
                                    .FirstOrDefault(a => a.NomGroupe == nomGroupe);

                                if (artiste == null)
                                {
                                    artiste = new Artiste
                                    {
                                        NomGroupe = nomGroupe,
                                        DescriptionArtiste = ""
                                    };
                                    _context.Artistes.Add(artiste);
                                    _context.SaveChanges();
                                }
                                artistes.Add(artiste);
                            }
                            // Dans le cas ou le string est vide ou null, on vérifie si il n'y à pas une planification juste avant le même jour
                            // En raison des spectacles groupé qui ont les même artistes
                            else if (string.IsNullOrEmpty(nomGroupe))
                            {
                                // on regarde la date de la planif actuel et on en cherche une qui ce passe le même jour mais avant la planif actuel
                                // on utilise sa durée pour vérifier si il y à un spectacle avant et qu'ils ne ce chevauche pas
                                DateTime dateEtHeureActuel = DateTime.Parse(data[i].Split(';')[11]);
                                var planificationExistante = _context.Planifications
                                    .AsNoTracking()
                                    .FirstOrDefault(p => p.IdSpectacle == idSpectacle && p.DateHeure.Date == dateEtHeureActuel.Date && p.DateHeure < dateEtHeureActuel);
                                if (planificationExistante != null)
                                {
                                    var dateExistante = planificationExistante.DateHeure;
                                    var dureeExistante = planificationExistante.IdSpectacleNavigation.Duree;
                                    var dateFinExistante = dateExistante.Add(dureeExistante.ToTimeSpan());

                                    if (dateFinExistante > dateEtHeureActuel)
                                    {
                                        continue;
                                    }
                                    else
                                    {
                                        // Si la planification existante ne chevauche pas, on prend les artistes de cette planification
                                        var artistesExistants = _context.Artistes
                                            .AsNoTracking()
                                            .Where(a => a.IdSpectacles.Any(s => s.IdSpectacle == planificationExistante.IdSpectacle))
                                            .ToList();
                                        if (artistesExistants != null)
                                        {
                                            foreach (var artisteItem in artistesExistants)
                                            {
                                                if (!artistes.Any(a => a.IdArtiste == artisteItem.IdArtiste))
                                                {
                                                    artistes.Add(artisteItem);
                                                }
                                            }
                                        }
                                        else
                                        {
                                            // Si aucun artiste n'est trouvé, on skip la ligne
                                            continue;
                                        }
                                    }
                                }
                                else
                                {
                                    continue;
                                }
                            }

                            // Deuxième artiste
                            nomGroupe = data[i].Split(';')[4];
                            if (!string.IsNullOrEmpty(nomGroupe))
                            {
                                var artiste = _context.Artistes
                                    .AsNoTracking()
                                    .FirstOrDefault(a => a.NomGroupe == nomGroupe);

                                if (artiste == null)
                                {
                                    artiste = new Artiste
                                    {
                                        NomGroupe = nomGroupe,
                                        DescriptionArtiste = ""
                                    };
                                    _context.Artistes.Add(artiste);
                                    _context.SaveChanges();
                                }
                                artistes.Add(artiste);
                            }

                            // Troisième artiste
                            nomGroupe = data[i].Split(';')[5];
                            if (!string.IsNullOrEmpty(nomGroupe))
                            {
                                var artiste = _context.Artistes
                                    .AsNoTracking()
                                    .FirstOrDefault(a => a.NomGroupe == nomGroupe);

                                if (artiste == null)
                                {
                                    artiste = new Artiste
                                    {
                                        NomGroupe = nomGroupe,
                                        DescriptionArtiste = ""
                                    };
                                    _context.Artistes.Add(artiste);
                                    _context.SaveChanges();
                                }
                                artistes.Add(artiste);
                            }
                            #endregion

                            #region ajout des relations
                            // Récupérer les instances complètes depuis la base de données pour manipuler les relations
                            // fullSpectacle c'est la récupération du spectacle au complet
                            var fullSpectacle = _context.Spectacles.Include(s => s.IdArtistes).FirstOrDefault(s => s.IdSpectacle == idSpectacle);
                            // fullPlanification c'est la récupération de la planification au complet
                            var fullPlanification = _context.Planifications.Include(p => p.Soirees).FirstOrDefault(p => p.IdPlanification == idPlanification);

                            if (fullSpectacle != null && artistes.Any())
                            {
                                foreach (var artisteItem in artistes)
                                {
                                    // Vérifier si la relation existe déjà
                                    if (!fullSpectacle.IdArtistes.Any(a => a.IdArtiste == artisteItem.IdArtiste))
                                    {
                                        // Récupérer l'artiste complètement
                                        var fullArtiste = _context.Artistes.Include(a => a.IdSpectacles).FirstOrDefault(a => a.IdArtiste == artisteItem.IdArtiste);
                                        if (fullArtiste != null)
                                        {
                                            fullSpectacle.IdArtistes.Add(fullArtiste);
                                            fullArtiste.IdSpectacles.Add(fullSpectacle);
                                        }
                                    }
                                }
                            }

                            if (fullPlanification != null && soirees.Any())
                            {
                                foreach (var soireeItem in soirees)
                                {
                                    // Vérifier si la soirée n'est pas déjà associée à la planification
                                    if (!fullPlanification.Soirees.Any(s => s.IdSoiree == soireeItem.IdSoiree))
                                    {
                                        // on récupère la soirée au complet
                                        var fullSoiree = _context.Soirees.Find(soireeItem.IdSoiree);
                                        if (fullSoiree != null)
                                        {
                                            // Associer la soirée à la planification
                                            fullSoiree.IdPlanification = fullPlanification.IdPlanification;
                                            fullSoiree.IdPlanificationNavigation = fullPlanification;
                                            fullPlanification.Soirees.Add(fullSoiree);
                                        }
                                    }
                                }
                            }

                            _context.SaveChanges();
                            #endregion
                        }
                        catch (Exception ex)
                        {
                            throw new InvalidOperationException($"Erreur lors du traitement de la ligne {i}: {ex.Message} \n, contenue du fichier : {data[i]}\n Voici l'erreur : ", ex);
                        }
                    }
                }

                return idPlanifications;
            });
        }
        public bool deleteByIdPlanif(int id)
        {
            var planifCible = _context.Planifications.Find(id);

            if (planifCible == null)
            {
                throw new InvalidOperationException($"Planification avec l'ID {id} introuvable.");
            }

            // On récupère l'id de TOUT afin de supprimer les relations et tout, seul saison et theatre et artistes ne seront pas supprimés
            int idSpectacle = planifCible.IdSpectacle;
            int idTheatre = planifCible.IdTheatre;
            int idSaison = planifCible.IdSaison;
            var spectacle = _context.Spectacles.Find(idSpectacle);
            var soirees = _context.Soirees.Where(s => s.IdPlanification == id).ToList();
            var tarifs = _context.Tarifs.Where(t => t.IdSpectacle == idSpectacle).ToList();
            var planif = _context.Planifications.Include(p => p.Soirees).FirstOrDefault(p => p.IdPlanification == id);

            // On supprime les relations entre le spectacle et les artistes
            if (planif != null)
            {
                _context.Planifications.Remove(planif);
                _context.SaveChanges();
            }

            // On supprime les tarifs associés au spectacle
            if (tarifs != null)
            {
                foreach (var tarif in tarifs)
                {
                    _context.Tarifs.Remove(tarif);
                }
                _context.SaveChanges();
            }

            // On supprime les soirées associées au spectacle
            if (soirees != null)
            {
                foreach (var soiree in soirees)
                {
                    _context.Soirees.Remove(soiree);
                }
                _context.SaveChanges();
            }

            // On supprime le spectacle
            if (spectacle != null)
            {
                _context.Spectacles.Remove(spectacle);
                _context.SaveChanges();
            }

            return _context.Spectacles.Find(id) == null;
        }
        public IEnumerable<object> getAllPlanif()
        {
            // Récupérer toutes les planifications avec leurs relations associées
            var data = _context.Planifications
                .Include(p => p.IdSaisonNavigation)
                .Include(p => p.IdSpectacleNavigation)
                    .ThenInclude(s => s.IdArtistes)
                .Include(p => p.IdSpectacleNavigation)
                    .ThenInclude(s => s.Tarifs)
                .Include(p => p.IdTheatreNavigation)
                .Include(p => p.Billetteries)
                .Include(p => p.Soirees)
                .ToList();

            var dataSerialiser = data.Select(p => new
            {
                IdPlanification = p.IdPlanification,
                DateHeure = p.DateHeure,
                NombrePlaces = p.NombrePlaces,
                Spectacle = p.IdSpectacleNavigation != null ? new
                {
                    IdSpectacle = p.IdSpectacleNavigation.IdSpectacle,
                    Titre = p.IdSpectacleNavigation.Titre,
                    Description = p.IdSpectacleNavigation.DescriptionSpectacle,
                    Duree = p.IdSpectacleNavigation.Duree.ToString() + " Heures",
                    Style = p.IdSpectacleNavigation.Style,
                    RestrictionEnfant = p.IdSpectacleNavigation.RestrictionEnfant
                } : null,
                Saison = p.IdSaisonNavigation != null ? new
                {
                    IdSaison = p.IdSaisonNavigation.IdSaison,
                    AnneeDebut = p.IdSaisonNavigation.AnneeDebut,
                    AnneeFin = p.IdSaisonNavigation.AnneeFin
                } : null,
                Theatre = p.IdTheatreNavigation != null ? new
                {
                    IdTheatre = p.IdTheatreNavigation.IdTheatre,
                    Nom = p.IdTheatreNavigation.Nom,
                    Adresse = p.IdTheatreNavigation.Adresse,
                    Capacite = p.IdTheatreNavigation.Capacite
                } : null,
                Soirees = p.Soirees?.Select(s => new
                {
                    IdSoiree = s.IdSoiree,
                    Titre = s.Titre,
                    Description = s.DescriptionSoiree
                }).ToList(),
                Billetteries = p.Billetteries?.Select(b => new
                {
                    IdBillet = b.IdBillet,
                    AcheteurNom = b.AcheteurNom,
                    AcheteurEmail = b.AcheteurEmail,
                    DateAchat = b.DateAchat,
                    Statut = b.Statut
                }).ToList()
            });

            return dataSerialiser;
        }
        public IEnumerable<object> getByIdPlanif(int id)
        {
            // Récupérer les planifications avec leurs relations associées
            var data = _context.Planifications
                .Include(p => p.IdSaisonNavigation)
                .Include(p => p.IdSpectacleNavigation)
                    .ThenInclude(s => s.IdArtistes)
                .Include(p => p.IdSpectacleNavigation)
                    .ThenInclude(s => s.Tarifs)
                .Include(p => p.IdTheatreNavigation)
                .Include(p => p.Billetteries)
                    .ThenInclude(b => b.IdTarifNavigation)
                .Include(p => p.Soirees)
                .Where(p => p.IdPlanification == id)
                .ToList();
            try { 
            // Convertir directement en objets anonymes pour éviter les références circulaires (j'en ai marre)
                var dataSerialiser = data.Select(p => new
                {
                    IdPlanification = p.IdPlanification,
                    DateHeure = p.DateHeure,
                    NombrePlaces = p.NombrePlaces,

                    Spectacle = p.IdSpectacleNavigation != null ? new
                    {
                        IdSpectacle = p.IdSpectacleNavigation.IdSpectacle,
                        Titre = p.IdSpectacleNavigation.Titre,
                        Description = p.IdSpectacleNavigation.DescriptionSpectacle,
                        Duree = p.IdSpectacleNavigation.Duree.ToString() + " Heures",
                        Style = p.IdSpectacleNavigation.Style,
                        RestrictionEnfant = p.IdSpectacleNavigation.RestrictionEnfant,

                        Artistes = p.IdSpectacleNavigation.IdArtistes?.Select(a => new
                        {
                            IdArtiste = a.IdArtiste,
                            NomGroupe = a.NomGroupe,
                            Description = a.DescriptionArtiste
                        }).ToList(),

                        Tarifs = p.IdSpectacleNavigation.Tarifs?.Select(t => new
                        {
                            IdTarif = t.IdTarif,
                            Categorie = t.Categorie,
                            Prix = t.Prix
                        }).ToList()
                    } : null,

                    Saison = p.IdSaisonNavigation != null ? new
                    {
                        IdSaison = p.IdSaisonNavigation.IdSaison,
                        AnneeDebut = p.IdSaisonNavigation.AnneeDebut,
                        AnneeFin = p.IdSaisonNavigation.AnneeFin
                    } : null,

                    Theatre = p.IdTheatreNavigation != null ? new
                    {
                        IdTheatre = p.IdTheatreNavigation.IdTheatre,
                        Nom = p.IdTheatreNavigation.Nom,
                        Adresse = p.IdTheatreNavigation.Adresse,
                        Capacite = p.IdTheatreNavigation.Capacite
                    } : null,

                    Soirees = p.Soirees?.Select(s => new
                    {
                        IdSoiree = s.IdSoiree,
                        Titre = s.Titre,
                        Description = s.DescriptionSoiree
                    }).ToList(),

                    Billetteries = p.Billetteries?.Select(b => new
                    {
                        IdBillet = b.IdBillet,
                        AcheteurNom = b.AcheteurNom,
                        AcheteurEmail = b.AcheteurEmail,
                        DateAchat = b.DateAchat,
                        Statut = b.Statut,

                        Tarif = b.IdTarifNavigation != null ? new
                        {
                            IdTarif = b.IdTarifNavigation.IdTarif,
                            Categorie = b.IdTarifNavigation.Categorie,
                            Prix = b.IdTarifNavigation.Prix
                        } : null
                    }).ToList()
                });
                return dataSerialiser;
            }
            catch (Exception ex)
            {
                if (ex is InvalidOperationException)
                {
                    throw new InvalidOperationException($"Erreur lors de la récupération des données: {ex.Message}", ex);
                }
                else
                {
                    throw new Exception($"Erreur lors de la récupération des données: {ex.Message}", ex);
                }
            }
        }
        public bool updatePlanif(int id, string[] data)
        {
            if (data == null || data.Length < 1)
            {
                throw new ArgumentNullException(nameof(data), "Les données sont manquantes ou insuffisantes");
            }

            if (data[0].Split(";")[0] == "string")
            {
                throw new Exception("Erreur: Le premier élément de la chaîne ne doit pas être 'string'.");
            }
            #region récupération des différents objets BDD
            var planification = _context.Planifications.Find(id);
            if (planification == null)
            {
                throw new InvalidOperationException($"Planification avec l'ID {id} introuvable.");
            }

            Spectacle? spectacle = _context.Spectacles.Find(planification.IdSpectacle);
            if (spectacle == null)
            {
                throw new InvalidOperationException($"Spectacle avec l'ID {planification.IdSpectacle} introuvable.");
            }

            // récupère tout les artistes ayant le spectacle en relation
            var artistes = _context.Artistes
                .Include(a => a.IdSpectacles)
                .Where(a => a.IdSpectacles.Any(s => s.IdSpectacle == spectacle.IdSpectacle))
                .ToList();
            if (artistes == null)
            {
                throw new InvalidOperationException($"Artistes avec le spectacle {spectacle.IdSpectacle} introuvable.");
            }

            var soirees = _context.Soirees
                .Include(s => s.IdPlanificationNavigation)
                .Where(s => s.IdPlanification == planification.IdPlanification)
                .ToList();
            if (soirees == null)
            {
                throw new InvalidOperationException($"Soirées avec la planification {planification.IdPlanification} introuvable.");
            }

            var tarifs = _context.Tarifs
                .Include(t => t.IdSpectacleNavigation)
                .Where(t => t.IdSpectacle == spectacle.IdSpectacle)
                .ToList();
            if (tarifs == null)
            {
                throw new InvalidOperationException($"Tarifs avec le spectacle {spectacle.IdSpectacle} introuvable.");
            }
            #endregion

            #region saison
            int idSaison = 0;

            if (data[0].Split(";")[0] != null && data[0].Split(";")[0] != "string")
            {
                int anneeDebut = toInt(data[0].Split(';')[0].Split("-")[0]);
                int anneeFin = toInt(data[0].Split(';')[0].Split("-")[1]);

                if (anneeDebut <= 2000)
                {
                    throw new InvalidOperationException($"Erreur: L'année de début ({anneeDebut}) doit être strictement supérieure à 2000.");
                }
                // Vérifier si la saison existe déjà
                var saison = _context.Saisons
                    .AsNoTracking()
                    .FirstOrDefault(s => s.AnneeDebut == anneeDebut && s.AnneeFin == anneeFin);
                if (saison == null)
                {
                    // Créer une nouvelle saison si elle n'existe pas
                    saison = new Saison
                    {
                        AnneeDebut = anneeDebut,
                        AnneeFin = anneeFin
                    };
                    _context.Saisons.Add(saison);
                    _context.SaveChanges();
                    idSaison = saison.IdSaison;
                }
                else
                {
                    idSaison = saison.IdSaison;
                }
            }
            #endregion

            #region spectacle
            int idSpectacle = 0;

            if (data[0].Split(";")[1] != null && data[0].Split(";")[1] != "string" && data[0].Split(";")[2] != null && data[0].Split(";")[2] != "string")
            {
                string titre = data[0].Split(';')[1];
                string description = data[0].Split(';')[2];
                // Vérifier si le spectacle existe déjà
                var spectacleExist = _context.Spectacles
                    .AsNoTracking()
                    .FirstOrDefault(s => s.Titre == titre && s.DescriptionSpectacle == description);
                if (spectacleExist == null)
                {
                    // Créer un nouveau spectacle s'il n'existe pas
                    spectacle.Titre = titre;
                    spectacle.DescriptionSpectacle = description;
                    _context.Spectacles.Update(spectacle);
                    _context.SaveChanges();
                    idSpectacle = spectacle.IdSpectacle;
                }
                else
                {
                    idSpectacle = spectacleExist.IdSpectacle;
                }
            }
            #endregion

            #region artistes
            if (data[0].Split(";")[3] != null && data[0].Split(";")[3] != "string" && data[0].Split(";")[4] != null && data[0].Split(";")[4] != "string" && data[0].Split(";")[5] != null && data[0].Split(";")[5] != "string")
            {
                var spectacleAvecArtistes = _context.Spectacles
                    .Include(s => s.IdArtistes)
                    .First(s => s.IdSpectacle == spectacle.IdSpectacle);

                List<string> nomsArtistesRequis = new List<string>();
                // on commence a 3 jusqu'a 5 car c'est la plage des artistes
                for (int i = 3; i <= 5; i++)
                {
                    string nom = data[0].Split(';')[i];
                    if (!string.IsNullOrEmpty(nom) && nom != "string")
                        nomsArtistesRequis.Add(nom);
                }

                var artistesAConserver = new List<Artiste>();

                // On parcourt les artistes requis pour vérifier s'ils existent déjà dans le spectacle
                foreach (string nomArtiste in nomsArtistesRequis)
                {
                    // Vérifier si le spectacle a déjà cet artiste
                    var artisteExistant = spectacleAvecArtistes.IdArtistes.FirstOrDefault(a => a.NomGroupe == nomArtiste);

                    if (artisteExistant != null)
                    {
                        // L'artiste est déjà associé au spectacle, on le garde
                        artistesAConserver.Add(artisteExistant);
                    }
                    else
                    {
                        // L'artiste n'est pas associe au spectacle, vérifier s'il existe dans la bdd
                        var artiste = _context.Artistes.FirstOrDefault(a => a.NomGroupe == nomArtiste);

                        if (artiste == null)
                        {
                            // L'artiste n'existe pas du tout, on le crée
                            artiste = new Artiste
                            {
                                NomGroupe = nomArtiste,
                                DescriptionArtiste = ""
                            };
                            _context.Artistes.Add(artiste);
                            _context.SaveChanges();
                        }

                        // On charge l'artiste avec ses relations
                        var artisteComplet = _context.Artistes.Include(a => a.IdSpectacles).First(a => a.IdArtiste == artiste.IdArtiste);

                        // On associe l'artiste au spectacle s'il n'est pas déjà associé
                        if (!artisteComplet.IdSpectacles.Any(s => s.IdSpectacle == spectacle.IdSpectacle))
                        {
                            artisteComplet.IdSpectacles.Add(spectacle);
                        }

                        artistesAConserver.Add(artisteComplet);
                    }
                }

                // On identifie d'abord les artistes à supprimer (ceux qui ne sont pas dans artistesAConserver)
                var artistesASupprimer = spectacleAvecArtistes.IdArtistes
                    .Where(a => !artistesAConserver.Any(ac => ac.IdArtiste == a.IdArtiste))
                    .ToList();

                // J'ai rappeler mon psy | la boucle permet de supprimer les relations entre le spectacle et les artistes qui ne sont plus requis
                foreach (var artisteASupprimer in artistesASupprimer)
                {
                    var artisteComplet = _context.Artistes
                        .Include(a => a.IdSpectacles)
                        .First(a => a.IdArtiste == artisteASupprimer.IdArtiste);

                    var spectacleARetirer = artisteComplet.IdSpectacles.FirstOrDefault(s => s.IdSpectacle == spectacle.IdSpectacle);
                    if (spectacleARetirer != null)
                    {
                        artisteComplet.IdSpectacles.Remove(spectacleARetirer);
                    }
                }

                // On supprime les artistes qui ne sont plus requis
                spectacleAvecArtistes.IdArtistes.Clear();
                foreach (var artisteAConserver in artistesAConserver)
                {
                    spectacleAvecArtistes.IdArtistes.Add(artisteAConserver);
                }

                _context.SaveChanges();
            }
            #endregion

            #region Style & Durée
            if (data[0].Split(";")[6] != null && data[0].Split(";")[6] != "string" && data[0].Split(";")[7] != null && data[0].Split(";")[7] != "string")
            {
                string style = data[0].Split(';')[6];
                if (!new[] { "Danse", "Theatre", "Creation", "Appel_a_Participation" }.Contains(style))
                {
                    throw new Exception($"Erreur: Le style '{style}' n'est pas valide.\n" +
                        $"Veuillez mettre l'un de ses quatres styles : Danse | Theatre | Creation | Appel_a_Participation");
                }
                spectacle.Style = style;

                // Mise à jour de la durée - Convertir les minutes en TimeOnly
                if (int.TryParse(data[0].Split(';')[7], out int minutes))
                {
                    int hours = minutes / 60;
                    int remainingMinutes = minutes % 60;
                    spectacle.Duree = new TimeOnly(hours, remainingMinutes, 0);
                }
                else
                {
                    // Si la conversion échoue, essayer avec TimeSpan.Parse
                    try
                    {
                        TimeSpan dureeTimeSpan = TimeSpan.Parse(data[0].Split(';')[7]);
                        if (dureeTimeSpan <= TimeSpan.Zero)
                        {
                            dureeTimeSpan = TimeSpan.FromMinutes(30);
                        }
                        spectacle.Duree = new TimeOnly(dureeTimeSpan.Hours, dureeTimeSpan.Minutes, dureeTimeSpan.Seconds);
                    }
                    catch
                    {
                        spectacle.Duree = new TimeOnly(0, 30, 0);
                    }
                }
            }
            #endregion

            #region Tarifs
            if (data[0].Split(";")[8] != null && data[0].Split(";")[8] != "string" && data[0].Split(";")[9] != null && data[0].Split(";")[9] != "string" && data[0].Split(";")[10] != null && data[0].Split(";")[10] != "string")
            {
                // Récupérer les tarifs existants pour ce spectacle
                var spectacleAvecTarifs = _context.Spectacles
                    .Include(s => s.Tarifs)
                    .First(s => s.IdSpectacle == spectacle.IdSpectacle);

                // ÉTAPE 1 : Mettre à jour/créer le tarif normal
                double prixNormal = toInt(data[0].Split(';')[8]);
                var tarifNormal = spectacleAvecTarifs.Tarifs.FirstOrDefault(t => t.Categorie == "tarif_normal");

                if (tarifNormal != null)
                {
                    tarifNormal.Prix = prixNormal;
                }
                else
                {
                    // Le tarif n'existe pas, on le crée
                    tarifNormal = new Tarif
                    {
                        Categorie = "tarif_normal",
                        Prix = prixNormal,
                        IdSpectacle = spectacle.IdSpectacle,
                        IdSpectacleNavigation = spectacle
                    };
                    _context.Tarifs.Add(tarifNormal);
                    spectacleAvecTarifs.Tarifs.Add(tarifNormal);
                }

                // ÉTAPE 2 : Mettre à jour/créer le tarif réduit
                double prixReduit = toInt(data[0].Split(';')[9]);
                var tarifReduit = spectacleAvecTarifs.Tarifs.FirstOrDefault(t => t.Categorie == "tarif_reduit");

                if (tarifReduit != null)
                {
                    // Le tarif existe, on met à jour son prix
                    tarifReduit.Prix = prixReduit;
                }
                else
                {
                    // Le tarif n'existe pas, on le crée
                    tarifReduit = new Tarif
                    {
                        Categorie = "tarif_reduit",
                        Prix = prixReduit,
                        IdSpectacle = spectacle.IdSpectacle,
                        IdSpectacleNavigation = spectacle
                    };
                    _context.Tarifs.Add(tarifReduit);
                    spectacleAvecTarifs.Tarifs.Add(tarifReduit);
                }

                double prixEnfant = toInt(data[0].Split(';')[10]);
                var tarifEnfant = spectacleAvecTarifs.Tarifs.FirstOrDefault(t => t.Categorie == "tarif_enfant");

                if (tarifEnfant != null)
                {
                    tarifEnfant.Prix = prixEnfant;
                }
                else
                {
                    tarifEnfant = new Tarif
                    {
                        Categorie = "tarif_enfant",
                        Prix = prixEnfant,
                        IdSpectacle = spectacle.IdSpectacle,
                        IdSpectacleNavigation = spectacle
                    };
                    _context.Tarifs.Add(tarifEnfant);
                    spectacleAvecTarifs.Tarifs.Add(tarifEnfant);
                }

                // Supprimer les tarifs qui ne correspondent pas aux catégories standards
                var tarifsValides = new[] { "tarif_normal", "tarif_reduit", "tarif_enfant" };
                var tarifsASupprimer = spectacleAvecTarifs.Tarifs
                    .Where(t => !tarifsValides.Contains(t.Categorie))
                    .ToList();

                foreach (var tarifASupprimer in tarifsASupprimer)
                {
                    _context.Tarifs.Remove(tarifASupprimer);
                    spectacleAvecTarifs.Tarifs.Remove(tarifASupprimer);
                }

                // Sauvegarder toutes les modifications
                _context.SaveChanges();
            }
            #endregion

            #region Date & heure
            if (data[0].Split(";")[11] != null && data[0].Split(";")[11] != "string")
            {
                DateTime dateHeure = DateTime.Parse(data[0].Split(';')[11]);
                planification.DateHeure = dateHeure;
            }
            #endregion

            #region Nom du théâtre
            int idTheatre = 0;

            if (data[0].Split(";")[12] != null && data[0].Split(";")[12] != "string")
            {
                string nomTheatre = data[0].Split(';')[12];
                string adresseTheatre = "18 Rue Colbert, 44000 Nantes";
                var theatre = _context.Theatres
                    .AsNoTracking()
                    .FirstOrDefault(t => t.Nom == nomTheatre && t.Adresse == adresseTheatre);
                if (theatre == null)
                {
                    theatre = new Theatre
                    {
                        Nom = nomTheatre,
                        Adresse = adresseTheatre,
                        Capacite = 200
                    };
                    _context.Theatres.Add(theatre);
                    _context.SaveChanges();
                    idTheatre = theatre.IdTheatre;
                }
                else
                {
                    idTheatre = theatre.IdTheatre;
                }
            }
            #endregion

            #region Soirées | Pas de vérif car ils peuvent tous être null
            int idSoiree1 = 0;
            int idSoiree2 = 0;
            int idSoiree3 = 0;

            string titreSoiree1 = data[0].Split(';')[13];
            string titreSoiree2 = data[0].Split(';')[14];
            string titreSoiree3 = data[0].Split(';')[15];

            // Première soirée
            if (titreSoiree1 != null && titreSoiree1 != "string")
            {
                var soiree1 = _context.Soirees
                    .AsNoTracking()
                    .FirstOrDefault(s => s.Titre == titreSoiree1 && s.IdPlanification == id);
                if (soiree1 == null)
                {
                    soiree1 = new Soiree
                    {
                        Titre = titreSoiree1,
                        DescriptionSoiree = "",
                        IdPlanification = id
                    };
                    _context.Soirees.Add(soiree1);
                    _context.SaveChanges();
                    idSoiree1 = soiree1.IdSoiree;
                }
                else
                {
                    idSoiree1 = soiree1.IdSoiree;
                }
            }
            // Deuxième soirée
            if (titreSoiree2 != null && titreSoiree2 != "string")
            {
                var soiree2 = _context.Soirees
                    .AsNoTracking()
                    .FirstOrDefault(s => s.Titre == titreSoiree2 && s.IdPlanification == id);
                if (soiree2 == null)
                {
                    soiree2 = new Soiree
                    {
                        Titre = titreSoiree2,
                        DescriptionSoiree = "",
                        IdPlanification = id
                    };
                    _context.Soirees.Add(soiree2);
                    _context.SaveChanges();
                    idSoiree2 = soiree2.IdSoiree;
                }
                else
                {
                    idSoiree2 = soiree2.IdSoiree;
                }
            }
            // Troisième soirée
            if (titreSoiree3 != null && titreSoiree3 != "string")
            {
                var soiree3 = _context.Soirees
                    .AsNoTracking()
                    .FirstOrDefault(s => s.Titre == titreSoiree3 && s.IdPlanification == id);
                if (soiree3 == null)
                {
                    soiree3 = new Soiree
                    {
                        Titre = titreSoiree3,
                        DescriptionSoiree = "",
                        IdPlanification = id
                    };
                    _context.Soirees.Add(soiree3);
                    _context.SaveChanges();
                    idSoiree3 = soiree3.IdSoiree;
                }
                else
                {
                    idSoiree3 = soiree3.IdSoiree;
                }
            }
            #endregion

            #region restriction enfant
            if (data[0].Split(";")[16] != null && data[0].Split(";")[16] != "string")
            {
                // Vérifier si la restriction enfant est activée
                spectacle.RestrictionEnfant = data[0].Split(';')[16].Trim('"', ' ') == "1" ? true : false;
            }
            #endregion

            #region relations entre le spectacle et les artistes
            if (artistes != null && artistes.Count > 0)
            {
                foreach (var artiste in artistes)
                {
                    if (!artiste.IdSpectacles.Any(s => s.IdSpectacle == spectacle.IdSpectacle))
                    {
                        artiste.IdSpectacles.Add(spectacle);
                        spectacle.IdArtistes.Add(artiste);
                    }
                }
            }
            #endregion

            #region relations entre la planification et les soirées
            if (soirees != null && soirees.Count > 0)
            {
                foreach (var soiree in soirees)
                {
                    if (!soiree.IdPlanificationNavigation.Soirees.Any(s => s.IdSoiree == soiree.IdSoiree))
                    {
                        soiree.IdPlanificationNavigation.Soirees.Add(soiree);
                        soiree.IdPlanificationNavigation = planification;
                    }
                }
            }
            #endregion

            #region relations entre le spectacle et les tarifs
            if (tarifs != null && tarifs.Count > 0)
            {
                foreach (var tarif in tarifs)
                {
                    if (!tarif.IdSpectacleNavigation.Tarifs.Any(t => t.IdTarif == tarif.IdTarif))
                    {
                        tarif.IdSpectacleNavigation.Tarifs.Add(tarif);
                        tarif.IdSpectacleNavigation = spectacle;
                    }
                }
            }
            #endregion

            #region relations entre la planification et le théâtre
            if (planification != null && planification.IdTheatreNavigation != null)
            {
                planification.IdTheatreNavigation = _context.Theatres.Find(idTheatre) ?? throw new InvalidOperationException($"le théâtre d'ID {idTheatre} n'a pas été trouvé");
                planification.IdTheatre = idTheatre;
            }
            #endregion

            #region relations entre la planification et la saison
            if (planification != null && planification.IdSaisonNavigation != null)
            {
                planification.IdSaisonNavigation = _context.Saisons.Find(idSaison) ?? throw new InvalidOperationException($"la saison d'id {idSaison} n'a pas été trouvé");
                planification.IdSaison = idSaison;
            }
            #endregion

            #region relations entre la planification et le spectacle
            if (planification != null && planification.IdSpectacleNavigation != null)
            {
                planification.IdSpectacleNavigation = _context.Spectacles.Find(idSpectacle) ?? throw new InvalidOperationException($"le spectacle d'id {idSpectacle} n'a pas été trouvé");
                planification.IdSpectacle = idSpectacle;
            }
            #endregion

            return true;
        }
        public async Task ajoutBilleterie(string[] data)
        {
            await Task.Run(() =>
            {
                int idBilletterie = 0;

                if (data == null || data.Length < 1)
                {
                    throw new ArgumentNullException(nameof(data), "Les données sont manquantes ou insuffisantes");
                }
                for (int i = 0; i < data.Length; i++)
                {
                    try
                    {
                        int idPlanification = toInt(data[i].Split(';')[0]);
                        int idTarif = toInt(data[i].Split(';')[1]);
                        DateTime dateAchat = DateTime.Parse(data[i].Split(';')[2]);
                        string nomAcheteur = data[i].Split(';')[3];
                        string emailAcheteur = data[i].Split(';')[4];

                        // Vérifier si la planification existe
                        var planification = _context.Planifications.Find(idPlanification);
                        if (planification == null)
                        {
                            throw new InvalidOperationException($"Planification avec l'ID {idPlanification} introuvable.");
                        }
                        // Vérifier si le tarif existe
                        var tarif = _context.Tarifs.Find(idTarif);
                        if (tarif == null)
                        {
                            throw new InvalidOperationException($"Tarif avec l'ID {idTarif} introuvable.");
                        }
                        // Créer une nouvelle billetterie
                        var billetterie = new Billetterie
                        {
                            IdPlanification = idPlanification,
                            IdTarif = idTarif,
                            AcheteurNom = nomAcheteur,
                            AcheteurEmail = emailAcheteur,
                            DateAchat = dateAchat,
                            Statut = "Payé",
                            PrixAchat = (int)tarif.Prix,
                        };

                        idBilletterie = billetterie.IdBillet;

                        // Ajouter la billetterie à la base de données
                        _context.Billetteries.Add(billetterie);
                        _context.SaveChanges();
                    }
                    catch (Exception ex)
                    {
                        // Journaliser l'erreur pour diagnostic
                        string logPath = Path.Combine(Environment.CurrentDirectory, "error_log.txt");
                        File.AppendAllText(logPath, $"{DateTime.Now}: Erreur lors du traitement de la ligne {i}: {ex.Message}\n{ex.StackTrace}\n\n");
                        // Vous pouvez décider si vous voulez continuer malgré l'erreur ou la propager
                        throw new InvalidOperationException($"Erreur lors du traitement de la ligne {i}: {ex.Message}", ex);
                    }
                }
                // Enregistrer les modifications dans la base de données
                _context.SaveChanges();

                return idBilletterie;
            });
        }
        public bool updateBilletterie(int id, string[] data)
        {
            if (data == null || data.Length < 1)
            {
                throw new ArgumentNullException(nameof(data), "Les données sont manquantes ou insuffisantes");
            }

            for (int i = 0; i < data.Length; i++)
            {
                try
                {
                    // Récupération des données dans l'ordre envoyé par le contrôleur
                    int idBilletterie = toInt(data[i].Split(';')[0]);
                    string statut = data[i].Split(';')[1];
                    string nomAcheteur = data[i].Split(';')[2];
                    string emailAcheteur = data[i].Split(';')[3];

                    // Vérifier si la billetterie existe
                    var billetterie = _context.Billetteries.Find(idBilletterie);
                    if (billetterie == null)
                    {
                        throw new InvalidOperationException($"Billetterie avec l'ID {idBilletterie} introuvable.");
                    }

                    // Mettre à jour les informations de la billetterie
                    billetterie.Statut = statut;
                    billetterie.AcheteurNom = nomAcheteur;
                    billetterie.AcheteurEmail = emailAcheteur;
                    // on ne met pas a jour le prix d'achat ni l'IdTarif, ils restent inchangés

                    _context.Billetteries.Update(billetterie);
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException($"Erreur lors du traitement de la ligne {i}: {ex.Message}", ex);
                }
            }

            // Ajouter SaveChanges() ici !!
            _context.SaveChanges();
            return true;
        }
        public bool deleteBilletterie(int id)
        {
            // Vérifier si la billetterie existe
            var billetterie = _context.Billetteries.Find(id);
            if (billetterie == null)
            {
                throw new InvalidOperationException($"Billetterie avec l'ID {id} introuvable.");
            }
            // Supprimer la billetterie
            _context.Billetteries.Remove(billetterie);
            _context.SaveChanges();
            return true;
        }
        public IEnumerable<object> getByIdBilletterie(int id)
        {
            try
            {
                var billetterie = _context.Billetteries
                    .Include(b => b.IdPlanificationNavigation)
                        .ThenInclude(p => p.IdSpectacleNavigation)
                            .ThenInclude(s => s.IdArtistes)
                    .Include(b => b.IdTarifNavigation)
                    .FirstOrDefault(b => b.IdBillet == id);
                if (billetterie == null)
                {
                    throw new InvalidOperationException($"Billetterie avec l'ID {id} introuvable.");
                }
                
                var dataToObject = new
                {
                    IdBillet = billetterie.IdBillet,
                    AcheteurNom = billetterie.AcheteurNom,
                    AcheteurEmail = billetterie.AcheteurEmail,
                    DateAchat = billetterie.DateAchat,
                    Statut = billetterie.Statut,
                    PrixAchat = billetterie.PrixAchat,
                    IdTarif = billetterie.IdTarif,
                    IdPlanification = billetterie.IdPlanification,
                };

                return new List<object> { dataToObject };
            }
            catch (Exception ex)
            {
                if (ex is InvalidOperationException)
                {
                    throw new InvalidOperationException($"Erreur lors de la récupération des données: {ex.Message}", ex);
                }
                else
                {
                    throw new Exception($"Erreur lors de la récupération des données: {ex.Message}", ex);
                }
            }
        }
        public IEnumerable<object> getAllBilletterie()
        {
            try
            {
                var billetteries = _context.Billetteries
                    .Include(b => b.IdPlanificationNavigation)
                        .ThenInclude(p => p.IdSpectacleNavigation)
                            .ThenInclude(s => s.IdArtistes)
                    .Include(b => b.IdTarifNavigation)
                    .ToList();
                var dataToObject = billetteries.Select(b => new
                {
                    IdBillet = b.IdBillet,
                    AcheteurNom = b.AcheteurNom,
                    AcheteurEmail = b.AcheteurEmail,
                    DateAchat = b.DateAchat,
                    Statut = b.Statut,
                    PrixAchat = b.PrixAchat,
                    IdTarif = b.IdTarif,
                    IdPlanification = b.IdPlanification,
                });
                return dataToObject;
            }
            catch (Exception ex)
            {
                if (ex is InvalidOperationException)
                {
                    throw new InvalidOperationException($"Erreur lors de la récupération des données: {ex.Message}", ex);
                }
                else
                {
                    throw new Exception($"Erreur lors de la récupération des données: {ex.Message}", ex);
                }
            }
        }
        /// <summary>
        /// Vérifie les chevauchements de planification, prennant en compte l'heure de début de spectacle + durée 
        /// (ex : spectacle eric antoine début a 14h et dure 1h et dans la même salle, le spectacle du rire qui débute a 14h50, il y à un chevauchement)
        /// </summary>
        /// <returns>Id+nom+heure+durée du premier spectacle | id+nom+heure+durée du second spectacle</returns>
        public IEnumerable<object> checkChevauchment()
        {
            // un getall des planifications
            var planifications = _context.Planifications
                .Include(p => p.IdSpectacleNavigation)
                .ToList();
            // on crée une liste pour stocker les chevauchements
            List<object> chevauchements = new();
            foreach (var plan in planifications)
            {
                int spectacleId = plan.IdSpectacle;
                var spectacle = _context.Spectacles
                    .Include(s => s.IdArtistes)
                    .FirstOrDefault(s => s.IdSpectacle == spectacleId);
                if (spectacle != null)
                {
                    // Vérifier les chevauchements avec d'autres planifications
                    var planifChevauchement = planifications
                        .Where(p => p.IdPlanification != plan.IdPlanification && p.IdTheatre == plan.IdTheatre)
                        .Where(p => p.DateHeure >= plan.DateHeure && p.DateHeure < plan.DateHeure.AddHours(spectacle.Duree.Hour + spectacle.Duree.Minute / 60.0))
                        .Select(p => new
                        {
                            IdPlanification = p.IdPlanification,
                            NomSpectacle = p.IdSpectacleNavigation.Titre,
                            DateHeure = p.DateHeure,
                            Duree = spectacle.Duree.ToString()
                        })
                        .ToList();
                    // si au moins un chevauchement est trouvé, on l'ajoute à la liste
                    if (planifChevauchement.Count > 0)
                    {
                        chevauchements.Add(new
                        {
                            IdPlanification = plan.IdPlanification,
                            NomSpectacle = spectacle.Titre,
                            DateHeure = plan.DateHeure,
                            Duree = spectacle.Duree.ToString(),
                            Chevauchements = planifChevauchement
                        });
                    }
                }
            }
            if (chevauchements.Count == 0)
            {
                // Même si c'est un envoie d'erreur, c'est en sois, une bonne nouvelle
                throw new InvalidOperationException("Aucun chevauchement trouvé.");
            }
            else
            {
                return chevauchements;
            }
        }
    }
}