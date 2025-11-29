using System.Collections.Generic;
using System.Threading.Tasks;

namespace DTO
{
    public interface IService<T>
    {
        IEnumerable<T> GetById(int id);
        IEnumerable<T> GetAll();
        Task<List<int>> Add(string[] data);
        T Update(int Id, string[] data);
        bool Delete(int Id);
    }
}