using System.Collections.Generic;
using System.Threading.Tasks;
using apilab_svs.Domain.Entities;

namespace apilab_svs.Domain.Interfaces
{
    public interface IParameterRepository
    {
        Task<IEnumerable<Parameter>> GetAllAsync();
        Task<IEnumerable<Parameter>> GetByGroupIdAsync(int parameterGroupId);
        Task<Parameter?> GetAsync(int parameterGroupId, string name);
        Task<int> AddAsync(Parameter parameter);
        Task<bool> UpdateAsync(Parameter parameter);
        Task<bool> DeleteAsync(int parameterGroupId, string name);
        Task<bool> DeleteByGroupIdAsync(int parameterGroupId);
    }
}
