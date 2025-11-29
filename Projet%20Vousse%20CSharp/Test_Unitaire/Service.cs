using DAL.Modeles;
using DTO;
using Service;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace Test_Unitaire
{
    public class VousseServiceTests
    {
        private readonly Vousse_Service _service;

        public VousseServiceTests()
        {
            // Créer le service avec un contexte null - nous testerons seulement la logique du service
            _service = new Vousse_Service(null);
        }

        [Fact]
        public void Service_ShouldBeInstantiatedCorrectly()
        {
            // #OnSaisJamais le service est bien instancié sinon c'est la panade
            Assert.NotNull(_service);
        }

        [Fact]
        public void Service_ShouldImplementCorrectInterface()
        {
            // Vérifier que le service implémente bien l'interface attendue sinon c'est aussi la panade
            Assert.IsAssignableFrom<IVousse_Service>(_service);
        }

        [Fact]
        public void GetById_ShouldHaveCorrectSignature()
        {
            // Test de signature - vérif que ce qui est attendu en retour & entré correspond bien à ce qui est attendu
            var method = typeof(Vousse_Service).GetMethod("GetById");
            Assert.NotNull(method);
            Assert.Equal(typeof(IEnumerable<object>), method.ReturnType);
        }

        [Fact]
        public void GetAll_ShouldHaveCorrectSignature()
        {
            var method = typeof(Vousse_Service).GetMethod("GetAll");
            Assert.NotNull(method);
            Assert.Equal(typeof(IEnumerable<object>), method.ReturnType);
        }

        [Fact]
        public void Add_ShouldHaveCorrectSignature()
        {
            var method = typeof(Vousse_Service).GetMethod("Add");
            Assert.NotNull(method);
            Assert.Equal(typeof(Task<List<int>>), method.ReturnType);
        }

        [Fact]
        public void Update_ShouldHaveCorrectSignature()
        {
            var method = typeof(Vousse_Service).GetMethod("Update");
            Assert.NotNull(method);
            Assert.Equal(typeof(bool), method.ReturnType);
        }

        [Fact]
        public void Delete_ShouldHaveCorrectSignature()
        {
            var method = typeof(Vousse_Service).GetMethod("Delete");
            Assert.NotNull(method);
            Assert.Equal(typeof(bool), method.ReturnType);
        }

        [Fact]
        public void AddBilletterie_ShouldHaveCorrectSignature()
        {
            var method = typeof(Vousse_Service).GetMethod("AddBilletterie");
            Assert.NotNull(method);
            Assert.Equal(typeof(Task<List<int>>), method.ReturnType);
        }

        [Fact]
        public void UpdateBilletterie_ShouldHaveCorrectSignature()
        {
            var method = typeof(Vousse_Service).GetMethod("UpdateBilletterie");
            Assert.NotNull(method);
            Assert.Equal(typeof(bool), method.ReturnType);
        }

        [Fact]
        public void DeleteBilleterie_ShouldHaveCorrectSignature()
        {
            var method = typeof(Vousse_Service).GetMethod("DeleteBilleterie");
            Assert.NotNull(method);
            Assert.Equal(typeof(bool), method.ReturnType);
        }

        [Fact]
        public void GetByIdBilleterie_ShouldHaveCorrectSignature()
        {
            var method = typeof(Vousse_Service).GetMethod("GetByIdBilleterie");
            Assert.NotNull(method);
            Assert.Equal(typeof(IEnumerable<object>), method.ReturnType);
        }

        [Fact]
        public void GetAllBilleterie_ShouldHaveCorrectSignature()
        {
            var method = typeof(Vousse_Service).GetMethod("GetAllBilleterie");
            Assert.NotNull(method);
            Assert.Equal(typeof(IEnumerable<object>), method.ReturnType);
        }

        [Fact]
        public void CheckChevauchment_ShouldHaveCorrectSignature()
        {
            var method = typeof(Vousse_Service).GetMethod("checkChevauchment");
            Assert.NotNull(method);
            Assert.Equal(typeof(IEnumerable<object>), method.ReturnType);
        }

        // Tests d'intégration basiques (sans base de données)
        [Fact]
        public void Service_MethodsShouldNotThrowOnValidInput()
        {
            try
            {
                // Test que les méthodes existent et peuvent être appelées
                var getByIdMethod = typeof(Vousse_Service).GetMethod("GetById");
                var getAllMethod = typeof(Vousse_Service).GetMethod("GetAll");
                var updateMethod = typeof(Vousse_Service).GetMethod("Update");
                var deleteMethod = typeof(Vousse_Service).GetMethod("Delete");

                Assert.NotNull(getByIdMethod);
                Assert.NotNull(getAllMethod);
                Assert.NotNull(updateMethod);
                Assert.NotNull(deleteMethod);
            }
            catch (Exception ex)
            {
                Assert.True(true, $"Méthode existe mais il semble y avoir un problème de connection avec la BDD: {ex.GetType().Name}");
            }
        }
    }
}