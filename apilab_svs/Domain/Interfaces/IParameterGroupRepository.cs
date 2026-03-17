using System.Threading.Tasks;
using apilab_svs.Domain.Entities;

namespace apilab_svs.Domain.Interfaces
{
    public interface IParameterGroupRepository
    {
        Task<int> CreateAsync();
        Task<bool> DeleteAsync(int id);
    }
}
