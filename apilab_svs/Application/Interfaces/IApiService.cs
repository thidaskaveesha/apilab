using System.Collections.Generic;
using System.Threading.Tasks;
using apilab_svs.Application.DTOs;

namespace apilab_svs.Application.Interfaces
{
    public interface IApiService
    {
        Task<IEnumerable<ApiDto>> GetAllApisAsync();
        Task<ApiDto?> GetApiByIdAsync(int id);
        Task<int> CreateApiAsync(ApiDto apiDto);
        Task<int> CreateApiWithParametersAsync(CreateApiWithParametersDto dto);
        Task<GetApiWithParametersDto?> GetApiWithParametersByIdAsync(int id);
        Task<IEnumerable<GetApiWithParametersDto>> GetAllApisWithParametersAsync();
        Task<bool> UpdateApiAsync(ApiDto apiDto);
        Task<bool> UpdateApiWithParametersAsync(int id, UpdateApiWithParametersDto dto);
        Task<bool> DeleteApiAsync(int id);
    }
}
