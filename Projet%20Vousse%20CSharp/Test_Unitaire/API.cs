using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using API.Controllers;
using Microsoft.AspNetCore.Mvc;
using DTO;

namespace Test_Unitaire.ApiTests
{
    public class VousseControllerTests // c'est l'API mais en terme de nommage on teste le controller de l'API
    {
        private readonly Mock<IVousse_Service> _mockService; // Je moq le service pour simuler les appels
        private readonly VousseController _controller; // Le contr�leur API qui est test�

        public VousseControllerTests()
        {
            _mockService = new Mock<IVousse_Service>();
            _controller = new VousseController(_mockService.Object);
        }

        [Fact]
        public void GetByIdPlanif_ReturnsOk_WhenItemExists()
        {
            // Arrange
            var id = 1;
            var planifData = new List<object> { new { Id = id, Titre = "Spectacle test" } };
            _mockService.Setup(s => s.GetById(id)).Returns(planifData); // Simulation de récupération de données

            // Act
            var result = _controller.GetByIdPlanif(id);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result); // Vérifie que le résultat est de type OkObjectResult
            Assert.Equal(planifData, okResult.Value); // Vérifie que la valeur retournée est celle attendue
            _mockService.Verify(s => s.GetById(id), Times.Once);
        }

        [Fact]
        public void GetByIdPlanif_ReturnsNotFound_WhenItemDoesNotExist()
        {
            // Arrange
            var id = 999;
            _mockService.Setup(s => s.GetById(id)).Returns(Enumerable.Empty<object>()); // Return empty collection instead of null

            // Act
            var result = _controller.GetByIdPlanif(id);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            Assert.NotNull(notFoundResult.Value);

            // converssion d'un dictionnaire pour v�rifier le message 
            var valueDict = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, object>>(
                Newtonsoft.Json.JsonConvert.SerializeObject(notFoundResult.Value));

            Assert.True(valueDict.ContainsKey("Message")); // au final 
            Assert.Contains("introuvable", valueDict["Message"].ToString());

            _mockService.Verify(s => s.GetById(id), Times.Once);
        }

        [Fact]
        public void GetAllPlanif_ReturnsOk_WhenItemsExist()
        {
            // Arrange
            var planifData = new List<object>
            {
                new { Id = 1, Titre = "Spectacle 1" },
                new { Id = 2, Titre = "Spectacle 2" }
            };
            _mockService.Setup(s => s.GetAll()).Returns(planifData); // Simulation de récupération de données

            // Act
            var result = _controller.GetAllPlanif();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(planifData, okResult.Value); // contrairement a après, la réponse n'a que le code de réponse, la suite aura des data en plus du code de réponse
            _mockService.Verify(s => s.GetAll(), Times.Once);
        }

        [Fact]
        public void GetAllPlanif_ReturnsNotFound_WhenNoItemsExist()
        {
            // Arrange
            _mockService.Setup(s => s.GetAll()).Returns(new List<object>()); // Simule qu'il n'y a pas d'items

            // Act
            var result = _controller.GetAllPlanif();

            // Assert
            Assert.IsType<NotFoundResult>(result);
            _mockService.Verify(s => s.GetAll(), Times.Once);
        }

        [Fact]
        public async Task AddPlanif_ReturnsOk_WhenSuccessful()
        {
            // Arrange
            var planif = new PlanificationAddFormat
            {
                Saison = "2024-2025",
                Titre = "Spectacle test",
                Description = "Description test",
                Artiste1 = "Artiste test",
                Style = "danse",
                Duree = "90",
                TarifNormal = "25",
                TarifReduit = "15",
                TarifEnfant = "10",
                DateHeure = "2024-09-05 14:00:00",
                NomTheatre = "Salle Francis Vousse",
                RestrictionEnfant = "0"
            };
            var createdIds = new List<int> { 1 };

            _mockService.Setup(s => s.Add(It.IsAny<string[]>())) // Simule l'ajout de la planification
                .ReturnsAsync(createdIds);

            // Act
            var result = await _controller.AddPlanif(planif);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);

            // utilisation du valuetype car la j'en ai marre
            var valueType = okResult.Value.GetType();
            var successProperty = valueType.GetProperty("Success");
            var createdIdsProperty = valueType.GetProperty("CreatedIds");

            Assert.NotNull(successProperty);
            Assert.NotNull(createdIdsProperty);

            Assert.True((bool)successProperty.GetValue(okResult.Value));
            Assert.Equal(createdIds, createdIdsProperty.GetValue(okResult.Value));

            _mockService.Verify(s => s.Add(It.IsAny<string[]>()), Times.Once);
        }

        [Fact]
        public async Task AddPlanif_ReturnsBadRequest_WhenTitleIsEmpty()
        {
            // Arrange
            var planif = new PlanificationAddFormat
            {
                Saison = "2024-2025",
                Titre = "",  // Titre vide qui doit déclencher BadRequest
                Description = "Description test",
                Artiste1 = "Artiste test",
                Style = "danse",
                Duree = "90",
                TarifNormal = "25",
                TarifReduit = "15",
                TarifEnfant = "10",
                DateHeure = "2024-09-05 14:00:00",
                NomTheatre = "Salle Francis Vousse",
                RestrictionEnfant = "0"
            };

            // Act
            var result = await _controller.AddPlanif(planif);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal(400, badRequestResult.StatusCode);
            Assert.NotNull(badRequestResult.Value);

            // Vérifier le message d'erreur
            var valueType = badRequestResult.Value.GetType();
            var successProperty = valueType.GetProperty("Success");
            var messageProperty = valueType.GetProperty("Message");

            Assert.NotNull(successProperty);
            Assert.NotNull(messageProperty);

            Assert.False((bool)successProperty.GetValue(badRequestResult.Value));
            Assert.Contains("titre", (string)messageProperty.GetValue(badRequestResult.Value),
                StringComparison.OrdinalIgnoreCase);

            // Vérifier que le service n'a jamais été appelé
            _mockService.Verify(s => s.Add(It.IsAny<string[]>()), Times.Never);
        }

        [Fact]
        public async Task UpdatePlanif_ReturnsOk_WhenSuccessful()
        {
            // Arrange
            var id = 1;
            var planif = new UpdatePlanifFormat
            {
                Saison = "2025-2026",
                Titre = "Spectacle test mis à jour",
                Description = "Description mise à jour",
                Artiste1 = "Artiste principal",
                Artiste2 = "Artiste secondaire",
                Artiste3 = "Artiste tertiaire",
                Style = "danse",
                Duree = "120",
                TarifNormal = "30",
                TarifReduit = "20",
                TarifEnfant = "15",
                DateHeure = "2025-10-05 16:00:00",
                NomTheatre = "Nouveau Théâtre",
                Soiree1 = "Soirée 1",
                Soiree2 = "Soirée 2",
                Soiree3 = "Soirée 3",
                RestrictionEnfant = "1"
            };

            _mockService.Setup(s => s.Update(id, It.IsAny<string[]>())).Returns(true);

            // Act
            var result = await Task.Run(() => _controller.UpdatePlanif(id, planif));

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            // Vérifier la structure de réponse encore et toujours
            var valueType = okResult.Value.GetType();
            var successProperty = valueType.GetProperty("Success");
            var messageProperty = valueType.GetProperty("Message");

            Assert.NotNull(successProperty);
            Assert.NotNull(messageProperty);
            Assert.True((bool)successProperty.GetValue(okResult.Value));
            Assert.Contains("réussie", (string)messageProperty.GetValue(okResult.Value));

            _mockService.Verify(s => s.Update(id, It.IsAny<string[]>()), Times.Once);
        }

        [Fact]
        public async Task UpdatePlanif_ReturnsNotFound_WhenItemDoesNotExist()
        {
            // Arrange
            var id = 999;
            var planif = new UpdatePlanifFormat
            {
                Saison = "2025-2026",
                Titre = "", // sans titre pour tester la validation du not found
                Description = "Description test",
                Artiste1 = "Artiste test",
                Artiste2 = "Artiste test 2",
                Artiste3 = "Artiste test 3",
                Style = "danse",
                Duree = "90",
                TarifNormal = "25",
                TarifReduit = "15",
                TarifEnfant = "10",
                DateHeure = "2025-10-05 16:00:00",
                NomTheatre = "Salle Test",
                Soiree1 = "Soirée test",
                Soiree2 = "Soirée test 2",
                Soiree3 = "Soirée test 3",
                RestrictionEnfant = "0"
            };

            _mockService.Setup(s => s.Update(id, It.IsAny<string[]>())).Returns(false);

            // Act
            var result = await Task.Run(() => _controller.UpdatePlanif(id, planif));

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);

            // Vérifier la structure de réponse
            var valueType = notFoundResult.Value.GetType();
            var successProperty = valueType.GetProperty("Success");
            var messageProperty = valueType.GetProperty("Message");

            Assert.NotNull(successProperty);
            Assert.NotNull(messageProperty);
            Assert.False((bool)successProperty.GetValue(notFoundResult.Value));
            Assert.Contains("introuvable", (string)messageProperty.GetValue(notFoundResult.Value));

            _mockService.Verify(s => s.Update(id, It.IsAny<string[]>()), Times.Once);
        }

        [Fact]
        public async Task UpdatePlanif_ReturnsBadRequest_WhenModelIsNull()
        {
            // Arrange
            var id = 1;
            UpdatePlanifFormat planif = null;

            // Act
            var result = await Task.Run(() => _controller.UpdatePlanif(id, planif));

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);

            // Vérifier la structure de réponse
            var valueType = badRequestResult.Value.GetType();
            var messageProperty = valueType.GetProperty("Message");

            Assert.NotNull(messageProperty);
            Assert.Contains("invalides", (string)messageProperty.GetValue(badRequestResult.Value));

            _mockService.Verify(s => s.Update(id, It.IsAny<string[]>()), Times.Never);
        }

        [Fact]
        public void DeletePlanif_ReturnsOk_WithResult()
        {
            // Arrange
            var id = 1;
            _mockService.Setup(s => s.Delete(id)).Returns(true);

            // Act
            var result = _controller.DeletePlanif(id);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.True((bool)okResult.Value);
            _mockService.Verify(s => s.Delete(id), Times.Once);
        }

        [Fact]
        public async Task AddBilletterie_ReturnsOk_WhenSuccessful()
        {
            // Arrange
            var billetterie = new BilleterieAddFormat
            {
                IdPlanification = 1,
                IdTarif = 2,
                DateAchat = "2024-05-15 10:30:00",
                NomAcheteur = "John Doe",
                EmailAcheteur = "john.doe@example.com"
            };

            var createdIds = new List<int> { 5 };
            _mockService.Setup(s => s.AddBilletterie(It.IsAny<string[]>())).ReturnsAsync(createdIds);

            // Act
            var result = await _controller.AddBilletterie(billetterie);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            // Vérifier la structure de réponse
            var valueType = okResult.Value.GetType();
            var successProperty = valueType.GetProperty("Success");
            var createdIdsProperty = valueType.GetProperty("CreatedIds");

            Assert.NotNull(successProperty);
            Assert.NotNull(createdIdsProperty);
            Assert.True((bool)successProperty.GetValue(okResult.Value));
            Assert.Equal(createdIds, createdIdsProperty.GetValue(okResult.Value));

            _mockService.Verify(s => s.AddBilletterie(It.IsAny<string[]>()), Times.Once);
        }

        [Fact]
        public async Task AddBilletterie_ReturnsBadRequest_WhenModelIsNull()
        {
            // Arrange
            BilleterieAddFormat billetterie = null;

            // Act
            var result = await _controller.AddBilletterie(billetterie);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);

            // Vérifier la structure de réponse
            var valueType = badRequestResult.Value.GetType();
            var messageProperty = valueType.GetProperty("Message");

            Assert.NotNull(messageProperty);
            Assert.Contains("invalides", (string)messageProperty.GetValue(badRequestResult.Value));

            _mockService.Verify(s => s.AddBilletterie(It.IsAny<string[]>()), Times.Never);
        }

        [Fact]
        public void UpdateBilleterie_ReturnsOk_WhenSuccessful()
        {
            // Arrange
            var id = 1;
            var billetterie = new UpdateBilletterieFormat
            {
                Status = "Remboursé",
                NomAcheteur = "Jane Doe",
                EmailAcheteur = "jane.doe@example.com"
            };

            _mockService.Setup(s => s.UpdateBilletterie(id, It.IsAny<string[]>())).Returns(true);

            // Act
            var result = _controller.UpdateBilleterie(id, billetterie);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.True((bool)okResult.Value);

            _mockService.Verify(s => s.UpdateBilletterie(id, It.IsAny<string[]>()), Times.Once);
        }

        [Fact]
        public void UpdateBilleterie_ThrowsException_WhenServiceFails()
        {
            // Arrange
            var id = 1;
            var billetterie = new UpdateBilletterieFormat
            {
                Status = "Remboursé",
                NomAcheteur = "Jane Doe",
                EmailAcheteur = "jane.doe@example.com"
            };

            _mockService.Setup(s => s.UpdateBilletterie(id, It.IsAny<string[]>()))
                .Throws(new Exception("Erreur de service"));

            // Act & Assert deux en 1 oui tu va me taper dessus, laisse moi faire mes conneries
            var exception = Assert.Throws<Exception>(() => _controller.UpdateBilleterie(id, billetterie));
            Assert.Contains("Erreur lors de la mise à jour", exception.Message);

            _mockService.Verify(s => s.UpdateBilletterie(id, It.IsAny<string[]>()), Times.Once);
        }

        [Fact]
        public void GetByIdBilleterie_ReturnsOk_WhenItemExists()
        {
            // Arrange
            var id = 1;
            var billetterieData = new List<object> { new { Id = id, AcheteurNom = "John Doe" } };
            _mockService.Setup(s => s.GetByIdBilleterie(id)).Returns(billetterieData);

            // Act
            var result = _controller.GetByIdBilleterie(id);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(billetterieData, okResult.Value);

            _mockService.Verify(s => s.GetByIdBilleterie(id), Times.Once);
        }

        [Fact]
        public void GetByIdBilleterie_ReturnsNotFound_WhenItemDoesNotExist()
        {
            // Arrange
            var id = 999;
            _mockService.Setup(s => s.GetByIdBilleterie(id)).Returns((IEnumerable<object>)null);

            // Act
            var result = _controller.GetByIdBilleterie(id);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);

            // Vérifier la structure de réponse
            var valueType = notFoundResult.Value.GetType();
            var successProperty = valueType.GetProperty("Success");
            var messageProperty = valueType.GetProperty("Message");

            Assert.NotNull(successProperty);
            Assert.NotNull(messageProperty);
            Assert.False((bool)successProperty.GetValue(notFoundResult.Value));
            Assert.Contains("introuvable", (string)messageProperty.GetValue(notFoundResult.Value));

            _mockService.Verify(s => s.GetByIdBilleterie(id), Times.Once);
        }

        [Fact]
        public void GetAllBilleterie_ReturnsOk_WhenItemsExist()
        {
            // Arrange
            var billeterieData = new List<object>
            {
                new { Id = 1, NomAcheteur = "Client 1" },
                new { Id = 2, NomAcheteur = "Client 2" }
            };
            _mockService.Setup(s => s.GetAllBilleterie()).Returns(billeterieData);

            // Act
            var result = _controller.GetAllBilleterie();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(billeterieData, okResult.Value);
            _mockService.Verify(s => s.GetAllBilleterie(), Times.Once);
        }

        [Fact]
        public void DeleteBilleterie_ReturnsOk_WhenSuccessful()
        {
            // Arrange
            var id = 1;
            _mockService.Setup(s => s.DeleteBilleterie(id)).Returns(true);

            // Act
            var result = _controller.DeleteBilleterie(id);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
            
            // Use the correct type from the actual value object
            var valueType = okResult.Value.GetType();
            var successProperty = valueType.GetProperty("Success");
            
            Assert.NotNull(successProperty);
            var successValue = successProperty.GetValue(okResult.Value);
            Assert.NotNull(successValue);
            Assert.True((bool)successValue);
            
            _mockService.Verify(s => s.DeleteBilleterie(id), Times.Once);
        }

        [Fact]
        public void CheckChevauchment_ReturnsOk_WhenOverlapsExist()
        {
            // Arrange
            var overlaps = new List<object> { new { Spectacle1 = "Test1", Spectacle2 = "Test2" } };
            _mockService.Setup(s => s.checkChevauchment()).Returns(overlaps);

            // Act
            var result = _controller.CheckChevauchment();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(overlaps, okResult.Value);
            _mockService.Verify(s => s.checkChevauchment(), Times.Once);
        }

        [Fact]
        public void CheckChevauchment_ReturnsNotFound_WhenNoOverlapsExist()
        {
            // Arrange
            _mockService.Setup(s => s.checkChevauchment()).Returns(new List<object>());

            // Act
            var result = _controller.CheckChevauchment();

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);

            // Vérifier la structure de réponse
            var valueType = notFoundResult.Value.GetType();
            var successProperty = valueType.GetProperty("Success");
            var messageProperty = valueType.GetProperty("Message");

            Assert.NotNull(successProperty);
            Assert.NotNull(messageProperty);
            Assert.False((bool)successProperty.GetValue(notFoundResult.Value));
            Assert.Contains("Aucun chevauchement", (string)messageProperty.GetValue(notFoundResult.Value));

            _mockService.Verify(s => s.checkChevauchment(), Times.Once);
        }
    }
}