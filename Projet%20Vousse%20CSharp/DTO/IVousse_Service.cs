namespace DTO
{
    public interface IVousse_Service
    {
        IEnumerable<object> GetById(int id);
        IEnumerable<object> GetAll();
        Task<List<int>> Add(string[] element);
        bool Update(int id, string[] element);
        bool Delete(int Id);
        Task<List<int>> AddBilletterie(string[] element);
        bool UpdateBilletterie(int id, string[] element);
        bool DeleteBilleterie(int Id);
        IEnumerable<object> GetByIdBilleterie(int id);
        IEnumerable<object> GetAllBilleterie();
        IEnumerable<object> checkChevauchment();
    }
}