using Microsoft.AspNetCore.Mvc;
using DTO;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace API.Controllers
{
    // Claude ma donné ceci pour modifier l'exemple sur l'api
    public class PlanificationAddFormat
    {
        [Required]
        [Description("Format: YYYY-YYYY (ex: 2024-2025)")]
        [DefaultValue("2024-2025")]
        public required string Saison { get; set; }

        [Required]
        [Description("Titre du spectacle")]
        [DefaultValue("L'envol des âmes")]
        public required string Titre { get; set; }

        [Required]
        [Description("Description détaillée du spectacle")]
        [DefaultValue("Un spectacle de danse contemporain explorant les émotions humaines.")]
        public required string Description { get; set; }

        [Required]
        [Description("Nom du premier artiste ou compagnie")]
        [DefaultValue("Compagnie Étoile Danse")]
        public required string Artiste1 { get; set; }

        [Description("Nom du deuxième artiste ou compagnie (peut être vide)")]
        [DefaultValue("Studio Arabesque")]
        public string? Artiste2 { get; set; }

        [Description("Nom du troisième artiste ou compagnie (peut être vide)")]
        [DefaultValue("Les Virtuoses du Mouvement")]
        public string? Artiste3 { get; set; }

        [Required]
        [Description("Style du spectacle (danse, theatre, creation, appel_a_participation)")]
        [DefaultValue("danse")]
        public required string Style { get; set; }

        [Required]
        [Description("Durée du spectacle en minutes")]
        [DefaultValue("90")]
        public required string Duree { get; set; }

        [Required]
        [Description("Prix du tarif normal")]
        [DefaultValue("25")]
        public required string TarifNormal { get; set; }

        [Required]
        [Description("Prix du tarif réduit")]
        [DefaultValue("15")]
        public required string TarifReduit { get; set; }

        [Required]
        [Description("Prix du tarif enfant")]
        [DefaultValue("10")]
        public required string TarifEnfant { get; set; }

        [Required]
        [Description("Date et heure du spectacle (format: YYYY-MM-DD HH:MM:SS)")]
        [DefaultValue("2024-09-05 14:00:00")]
        public required string DateHeure { get; set; }

        [Required]
        [Description("Nom du théâtre")]
        [DefaultValue("Salle Francis Vousse")]
        public required string NomTheatre { get; set; }

        [Description("Nom de la première soirée (peut être vide)")]
        [DefaultValue("La tête dans la toile")]
        public string? Soiree1 { get; set; }

        [Description("Nom de la deuxième soirée (peut être vide)")]
        [DefaultValue("La présentation de Wankil Studio")]
        public string? Soiree2 { get; set; }

        [Description("Nom de la troisième soirée (peut être vide)")]
        [DefaultValue("Pirate des Caraïbes 6")]
        public string? Soiree3 { get; set; }

        [Required]
        [Description("Restriction enfant (0 = non, 1 = oui)")]
        [DefaultValue("0")]
        public required string RestrictionEnfant { get; set; }
    }

    public class UpdatePlanifFormat
    {
        [Required]
        [Description("Format: YYYY-YYYY (ex: 2024-2025)")]
        [DefaultValue("2025-2026")]
        public required string Saison { get; set; } // 0
        [Required]
        [Description("Titre du spectacle")]
        [DefaultValue("L'envol des âmes")]
        public required string Titre { get; set; } // 1
        [Description("Description détaillée du spectacle")]
        [DefaultValue("Un spectacle de danse contemporain explorant les émotions humaines.")]
        public required string Description { get; set; } // 2
        [Required]
        [Description("Nom de la première compagnie d'artistes")]
        [DefaultValue("Compagnie Étoile Danse")]
        public required string Artiste1 { get; set; } // 3
        [Required]
        [Description("Nom de la deuxième compagnie d'artistes (peut être vide)")]
        [DefaultValue("Studio Arabesque")]
        public required string Artiste2 { get; set; } // 4
        [Required]
        [Description("Nom de la troisième compagnie d'artistes (peut être vide)")]
        [DefaultValue("Les Virtuoses du Mouvement")]
        public required string Artiste3 { get; set; } // 5
        [Required]
        [Description("Style du spectacle (danse, theatre, creation, appel_a_participation)")]
        [DefaultValue("danse")]
        public required string Style { get; set; } // 6
        [Required]
        [Description("Durée du spectacle en minutes")]
        [DefaultValue("90")]
        public required string Duree { get; set; } // 7
        [Required]
        [Description("Prix du tarif normal")]
        [DefaultValue("25")]
        public required string TarifNormal { get; set; } // 8
        [Required]
        [Description("Prix du tarif réduit")]
        [DefaultValue("15")]
        public required string TarifReduit { get; set; } // 9
        [Required]
        [Description("Prix du tarif enfant")]
        [DefaultValue("10")]
        public required string TarifEnfant { get; set; } // 10
        [Required]
        [Description("Date et heure du spectacle (format: YYYY-MM-DD HH:MM:SS)")]
        [DefaultValue("2024-09-05 14:00:00")]
        public required string DateHeure { get; set; } // 11
        [Required]
        [Description("Nom du théâtre")]
        [DefaultValue("Salle Francis Vousse")]
        public required string NomTheatre { get; set; } // 12
        [Description("Nom de la première soirée (peut être vide)")]
        [DefaultValue("Le bal de la nuit")]
        public required string Soiree1 { get; set; } // 13
        [Description("Nom de la deuxième soirée (peut être vide)")]
        [DefaultValue("string")]
        public required string Soiree2 { get; set; } // 14
        [Description("Nom de la troisième soirée (peut être vide)")]
        [DefaultValue("string")]
        public required string Soiree3 { get; set; } // 15
        [Required]
        [Description("Restriction enfant (0 = non, 1 = oui)")]
        [DefaultValue("0")]
        public required string RestrictionEnfant { get; set; } // 16
    }

    // à refaire pour matcher avec le CSV : id;civilite;nom;prenom;Spectacle;horaire;lieu;prix;typeTarif
    public class BilleterieAddFormat
    {
        [Required]
        [Description("Id de planification")]
        [DefaultValue("1")]
        public required int IdPlanification { get; set; } // 0
        [Required]
        [Description("id de tarifs")]
        [DefaultValue("1")]
        public required int IdTarif { get; set; } // 1
        [Required]
        [Description("Date d'achat")]
        [DefaultValue("2024-09-05 14:00:00")]
        public required string DateAchat { get; set; } // 2
        [Required]
        [Description("Nom de la personne qui a acheté le billet")]
        [DefaultValue("Johnny Depp")]
        public required string NomAcheteur { get; set; } // 3
        [Required]
        [Description("EMail de l'acheteur")]
        public required string EmailAcheteur { get; set; } // 4
    }

    public class UpdateBilletterieFormat
    {
        [Required]
        [Description("Status")]
        [DefaultValue("Acheter")]
        public required string Status { get; set; } // 1
        [Required]
        [Description("Nom de l'acheteur")]
        [DefaultValue("Johnny Depp")]
        public required string NomAcheteur { get; set; } // 2
        [Required]
        [Description("Email de l'acheteur")]
        public required string EmailAcheteur { get; set; } // 3
    }

    [ApiController]
    [Route("[controller]/[action]")]
    public class VousseController : ControllerBase
    {
        private readonly IVousse_Service _service;
        public VousseController(IVousse_Service service)
        {
            _service = service;
        }
        [HttpGet("{id}")]
        [Produces("application/json")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(object))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(object))]
        [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(object))]
        public IActionResult GetByIdPlanif(int id)
        {
            var result = _service.GetById(id);

            if (result == null || !result.Any())
            {
                return NotFound(new { Message = $"La planification avec l'ID {id} est introuvable." });
            }

            return Ok(result);
        }
        [HttpGet]
        public IActionResult GetAllPlanif()
        {
            var result = _service.GetAll();
            if (result == null || !result.Any())
            {
                return NotFound();
            }
            else
            {
                return Ok(result);
            }
        }
        [HttpPost]
        [Produces("application/json")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(object))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(object))]
        [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(object))]
        public async Task<IActionResult> AddPlanif([FromBody] PlanificationAddFormat element)
        {
            try
            {
                if (element == null)
                {
                    return BadRequest(new
                    {
                        Success = false,
                        Message = "Les données d'entrée sont invalides ou vides",
                        Format = "Utilisez le schéma JSON indiqué ci-dessus"
                    });
                }

                // Validation explicite du titre avant d'appeler le service
                if (string.IsNullOrWhiteSpace(element.Titre))
                {
                    return BadRequest(new
                    {
                        Success = false,
                        Message = "Le titre du spectacle ne peut pas être vide."
                    });
                }

                string[] dataArray = new string[]
                {
            $"{element.Saison};{element.Titre};{element.Description};{element.Artiste1};{element.Artiste2};{element.Artiste3};{element.Style};{element.Duree};{element.TarifNormal};{element.TarifReduit};{element.TarifEnfant};{element.DateHeure};{element.NomTheatre};{element.Soiree1};{element.Soiree2};{element.Soiree3};{element.RestrictionEnfant}",
                };

                var result = await _service.Add(dataArray);
                return Ok(new { Success = true, CreatedIds = result });
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("titre", StringComparison.OrdinalIgnoreCase))
            {
                // Capturer spécifiquement les exceptions liées au titre
                return BadRequest(new
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                // Autres exceptions continuent à générer des erreurs 500
                string errorLog = $"{DateTime.Now}: Erreur lors de l'ajout:\n{ex.Message}\n{ex.StackTrace}\n";

                if (ex.InnerException != null)
                {
                    errorLog += $"Exception interne: {ex.InnerException.Message}\n{ex.InnerException.StackTrace}\n";
                }

                return StatusCode(500, new
                {
                    Success = false,
                    Error = ex.Message,
                    Details = ex.InnerException?.Message
                });
            }
        }

        [HttpPut("{id}")]
        [Produces("application/json")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(object))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(object))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(object))]
        [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(object))]
        public IActionResult UpdatePlanif(int id, [FromBody] UpdatePlanifFormat element)
        {
            try
            {
                if (element == null)
                {
                    return BadRequest(new
                    {
                        Message = "Les données d'entrée sont invalides ou vides",
                        Format = "Utilisez le schéma JSON indiqué ci-dessus"
                    });
                }

                string[] dataArray = new string[]
                {
                    $"{element.Saison};{element.Titre};{element.Description};{element.Artiste1};{element.Artiste2};{element.Artiste3};{element.Style};{element.Duree};{element.TarifNormal};{element.TarifReduit};{element.TarifEnfant};{element.DateHeure};{element.NomTheatre};{element.Soiree1};{element.Soiree2};{element.Soiree3};{element.RestrictionEnfant}"
                };

                var result = _service.Update(id, dataArray);

                if (result)
                {
                    return Ok(new { Success = true, Message = "Mise à jour réussie." });
                }
                else
                {
                    return NotFound(new { Success = false, Message = "L'élément avec l'ID spécifié est introuvable." });
                }
            }
            catch (Exception ex)
            {
                // idem que plus haut
                string errorLog = $"{DateTime.Now}: Erreur lors de la mise à jour:\n{ex.Message}\n{ex.StackTrace}\n";

                if (ex.InnerException != null)
                {
                    errorLog += $"Exception interne: {ex.InnerException.Message}\n{ex.InnerException.StackTrace}\n";
                }

                return StatusCode(500, new
                {
                    Success = false,
                    Error = ex.Message,
                    Details = ex.InnerException?.Message
                });
            }
        }

        [HttpDelete("{id}")]
        public IActionResult DeletePlanif(int id)
        {
            var result = _service.Delete(id);
            return Ok(result);
        }

        [HttpPost]
        [Produces("application/json")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(object))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(object))]
        [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(object))]
        public async Task<IActionResult> AddBilletterie([FromBody] BilleterieAddFormat element)
        {
            try
            {
                if (element == null)
                {
                    return BadRequest(new
                    {
                        Message = "Les données d'entrée sont invalides ou vides",
                        Format = "Utilisez le schéma JSON indiqué ci-dessus"
                    });
                }

                var result = await _service.AddBilletterie(new string[]
                {
                    $"{element.IdPlanification};{element.IdTarif};{element.DateAchat};{element.NomAcheteur};{element.EmailAcheteur}"
                });

                var logger = new StreamWriter("billetterie_log.txt", true);
                logger.WriteLine($"{DateTime.Now}: Billetterie ajoutée avec succès. ID: {string.Join(", ", result)}");
                logger.Close();


                if (result == null)
                {
                    return NotFound(new { Success = false, Message = "L'élément avec l'ID spécifié est introuvable." });
                }
                else
                {
                    return Ok(new { Success = true, CreatedIds = result });
                }
            }
            catch (Exception ex)
            {
                // Journaliser l'erreur dans un fichier
                string errorLog = $"{DateTime.Now}: Erreur lors de l'ajout de la billetterie:\n{ex.Message}\n{ex.StackTrace}\n";

                if (ex.InnerException != null)
                {
                    errorLog += $"Exception interne: {ex.InnerException.Message}\n{ex.InnerException.StackTrace}\n";
                }

                return StatusCode(500, new
                {
                    Success = false,
                    Error = ex.Message,
                    Details = ex.InnerException?.Message
                });
            }
        }

        [HttpPut("{id}")]
        [Produces("application/json")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(object))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(object))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(object))]
        [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(object))]
        public IActionResult UpdateBilleterie(int id, [FromBody] UpdateBilletterieFormat element)
        {
            try
            {
                var result = _service.UpdateBilletterie(id, new string[]
                {
                    $"{id};{element.Status};{element.NomAcheteur};{element.EmailAcheteur}"
                });
                return Ok(result);
            }
            catch (Exception ex)
            {
                throw new Exception("Erreur lors de la mise à jour de la billetterie", ex);
            }
        }

        [HttpGet("{id}")]
        [Produces("application/json")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(object))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(object))]
        [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(object))]
        public IActionResult GetByIdBilleterie(int id)
        {
            var result = _service.GetByIdBilleterie(id);
            if (result == null)
            {
                return NotFound(new { Success = false, Message = "L'élément avec l'ID spécifié est introuvable." });
            }
            else
            {
                return Ok(result);
            }
        }

        [HttpGet]
        [Produces("application/json")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(object))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(object))]
        [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(object))]
        public IActionResult GetAllBilleterie()
        {
            var result = _service.GetAllBilleterie();
            if (result == null || !result.Any())
            {
                return NotFound(new { Success = false, Message = "Aucun élément trouvé." });
            }
            else
            {
                return Ok(result);
            }
        }

        [HttpDelete("{id}")]
        [Produces("application/json")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(object))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(object))]
        [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(object))]
        public IActionResult DeleteBilleterie(int id)
        {
            var result = _service.DeleteBilleterie(id);
            if (result)
            {
                return Ok(new { Success = true, Message = "Suppression réussie." });
            }
            else
            {
                return NotFound(new { Success = false, Message = "L'élément avec l'ID spécifié est introuvable." });
            }
        }

        [HttpGet]
        [Produces("application/json")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(object))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(object))]
        [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(object))]
        public IActionResult CheckChevauchment()
        {
            try
            {
                var result = _service.checkChevauchment();
                if (result == null || !result.Any())
                {
                    return NotFound(new { Success = false, Message = "Aucun chevauchement trouvé." });
                }
                else
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                // toujours le même principe
                string errorLog = $"{DateTime.Now}: Erreur lors de la vérification des chevauchements:\n{ex.Message}\n{ex.StackTrace}\n";
                if (ex.InnerException != null)
                {
                    errorLog += $"Exception interne: {ex.InnerException.Message}\n{ex.InnerException.StackTrace}\n";
                }
                return StatusCode(500, new
                {
                    Success = false,
                    Error = ex.Message,
                    Details = ex.InnerException?.Message
                });
            }
        }
    }
}
