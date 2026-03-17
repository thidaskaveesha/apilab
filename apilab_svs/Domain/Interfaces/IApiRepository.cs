using System.Collections.Generic;
using System.Threading.Tasks;
using apilab_svs.Domain.Entities;

namespace apilab_svs.Domain.Interfaces
{
    public interface IApiRepository
    {
        Task<IEnumerable<Api>> GetAllAsync();
        Task<Api?> GetByIdAsync(int id);
        Task<int> AddAsync(Api api);
        Task<bool> UpdateAsync(Api api);
        Task<bool> DeleteAsync(int id);
    }
}
