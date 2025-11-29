using DTO;
using DAL.Modeles;

namespace Service
{
    public class Vousse_Service : IVousse_Service
    {
        DAL.Reception reception = new DAL.Reception();
        private VousseContext? context;

        public Vousse_Service(VousseContext context)
        {
            this.context = context;
        }

        public IEnumerable<object> GetById(int id)
        {
            var item = reception.getByIdPlanif(id);
            return item;
        }

        public IEnumerable<object> GetAll()
        {
            var items = reception.getAllPlanif();
            return items;
        }

        public async Task<List<int>> Add(string[] element)
        {
            await reception.ajoutPlanif(element);
            return new List<int>();
        }

        public bool Update(int id, string[] element)
        {
            bool result = reception.updatePlanif(id, element);
            return result;
        }

        public bool Delete(int Id)
        {
            bool result = reception.deleteByIdPlanif(Id);
            return result;
        }

        public async Task<List<int>> AddBilletterie(string[] element)
        {
            await reception.ajoutBilleterie(element);
            return new List<int>();
        }
        public bool UpdateBilletterie(int id, string[] element)
        {
            bool result = reception.updateBilletterie(id, element);
            return result;
        }
        public bool DeleteBilleterie(int Id)
        {
            bool result = reception.deleteBilletterie(Id);
            return result;
        }

        public IEnumerable<object> GetByIdBilleterie(int id)
        {
            var item = reception.getByIdBilletterie(id);
            return item;
        }

        public IEnumerable<object> GetAllBilleterie()
        {
            var items = reception.getAllBilletterie();
            return items;
        }

        public IEnumerable<object> checkChevauchment()
        {
            var items = reception.checkChevauchment();
            return items;
        }
    }
}
