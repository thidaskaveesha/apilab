using System.Threading.Tasks;
using apilab_svs.Domain.Entities;

namespace apilab_svs.Application.Interfaces
{
    public interface IESBService
    {
        Task<ExecuteApiResponse> ExecuteApiAsync(ExecuteApiRequest request, Api apiRecord);
    }
}

