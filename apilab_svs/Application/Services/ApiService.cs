using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using apilab_svs.Application.DTOs;
using apilab_svs.Application.Interfaces;
using apilab_svs.Domain.Entities;
using apilab_svs.Domain.Interfaces;

namespace apilab_svs.Application.Services
{
    public class ApiService : IApiService
    {
        private readonly IApiRepository _apiRepository;
        private readonly IParameterGroupRepository _parameterGroupRepository;
        private readonly IParameterRepository _parameterRepository;

        public ApiService(IApiRepository apiRepository, IParameterGroupRepository parameterGroupRepository, IParameterRepository parameterRepository)
        {
            _apiRepository = apiRepository;
            _parameterGroupRepository = parameterGroupRepository;
            _parameterRepository = parameterRepository;
        }

        public async Task<IEnumerable<ApiDto>> GetAllApisAsync()
        {
            var apis = await _apiRepository.GetAllAsync();
            return apis.Select(MapToDto);
        }

        public async Task<ApiDto?> GetApiByIdAsync(int id)
        {
            var api = await _apiRepository.GetByIdAsync(id);
            return api == null ? null : MapToDto(api);
        }

        public async Task<int> CreateApiAsync(ApiDto apiDto)
        {
            var api = MapToEntity(apiDto);
            return await _apiRepository.AddAsync(api);
        }

        public async Task<int> CreateApiWithParametersAsync(CreateApiWithParametersDto dto)
        {
            // 1. Create Parameter Group
            int groupId = await _parameterGroupRepository.CreateAsync();

            // 2. Insert Root Parameters
            foreach (var rootParamDto in dto.Parameters)
            {
                var rootParam = new Parameter
                {
                    ParameterGroupId = groupId,
                    Name = rootParamDto.Name,
                    Type = rootParamDto.Type,
                    IsRequired = rootParamDto.IsRequired,
                    IsRootParameter = true,
                    RootParameterId = null
                };

                int rootParamId = await _parameterRepository.AddAsync(rootParam);

                // 3. Insert Child Parameters for this Root Parameter
                if (rootParamDto.ChildParameters != null && rootParamDto.ChildParameters.Any())
                {
                    foreach (var childParamDto in rootParamDto.ChildParameters)
                    {
                        var childParam = new Parameter
                        {
                            ParameterGroupId = groupId,
                            Name = childParamDto.Name,
                            Type = childParamDto.Type,
                            IsRequired = childParamDto.IsRequired,
                            IsRootParameter = false,
                            RootParameterId = rootParamId // Use the ID we just got
                        };

                        await _parameterRepository.AddAsync(childParam);
                    }
                }
            }

            // 4. Create the API itself
            var api = new Api
            {
                Title = dto.Title,
                Resource = dto.Resource,
                Method = dto.Method,
                ApiKey = dto.ApiKey,
                ParameterGroupId = groupId
            };

            return await _apiRepository.AddAsync(api);
        }

        public async Task<bool> UpdateApiAsync(ApiDto apiDto)
        {
            var api = MapToEntity(apiDto);
            return await _apiRepository.UpdateAsync(api);
        }

        public async Task<GetApiWithParametersDto?> GetApiWithParametersByIdAsync(int id)
        {
            var api = await _apiRepository.GetByIdAsync(id);
            if (api == null) return null;

            var dto = new GetApiWithParametersDto
            {
                Id = api.Id,
                Title = api.Title,
                Resource = api.Resource,
                Method = api.Method,
                //ApiKey = api.ApiKey,
                ParameterGroupId = api.ParameterGroupId
            };

            if (api.ParameterGroupId.HasValue)
            {
                var allParams = await _parameterRepository.GetByGroupIdAsync(api.ParameterGroupId.Value);
                dto.Parameters = BuildParameterTree(allParams.ToList(), null);
            }

            return dto;
        }

        private List<ParameterNodeDto> BuildParameterTree(List<Parameter> allParams, int? parentId)
        {
            var nodes = new List<ParameterNodeDto>();
            var children = parentId == null 
                ? allParams.Where(p => p.IsRootParameter)
                : allParams.Where(p => p.RootParameterId == parentId);

            foreach (var child in children)
            {
                var node = new ParameterNodeDto
                {
                    Id = child.Id,
                    Name = child.Name,
                    Type = child.Type,
                    IsRequired = child.IsRequired,
                    ChildParameters = BuildParameterTree(allParams, child.Id)
                };
                nodes.Add(node);
            }
            return nodes;
        }

        public async Task<IEnumerable<GetApiWithParametersDto>> GetAllApisWithParametersAsync()
        {
            var apis = await _apiRepository.GetAllAsync();
            var allParams = (await _parameterRepository.GetAllAsync()).ToList();

            var result = new List<GetApiWithParametersDto>();

            foreach (var api in apis)
            {

                var dto = new GetApiWithParametersDto
                {
                    Id = api.Id,
                    Title = api.Title,
                    Resource = api.Resource,
                    Method = api.Method,
                    //ApiKey = api.ApiKey,
                    ParameterGroupId = api.ParameterGroupId
                };

                if (api.ParameterGroupId.HasValue)
                {
                    var apiParams = allParams.Where(p => p.ParameterGroupId == api.ParameterGroupId.Value).ToList();
                    dto.Parameters = BuildParameterTree(apiParams, null);
                }

                result.Add(dto);
            }

            return result;
        }

        public async Task<bool> UpdateApiWithParametersAsync(int id, UpdateApiWithParametersDto dto)
        {
            var api = await _apiRepository.GetByIdAsync(id);
            if (api == null) return false;

            api.Title = dto.Title;
            api.Resource = dto.Resource;
            api.Method = dto.Method;
            api.ApiKey = dto.ApiKey;

            // If we don't have a parameter group but we are adding parameters, create one
            if (!api.ParameterGroupId.HasValue && dto.Parameters.Any())
            {
                api.ParameterGroupId = await _parameterGroupRepository.CreateAsync();
            }

            await _apiRepository.UpdateAsync(api);

            if (api.ParameterGroupId.HasValue)
            {
                // Delete existing ones explicitly to recreate clean
                await _parameterRepository.DeleteByGroupIdAsync(api.ParameterGroupId.Value);

                // Insert new ones
                foreach (var rootParamDto in dto.Parameters)
                {
                    var rootParam = new Parameter
                    {
                        ParameterGroupId = api.ParameterGroupId.Value,
                        Name = rootParamDto.Name,
                        Type = rootParamDto.Type,
                        IsRequired = rootParamDto.IsRequired,
                        IsRootParameter = true,
                        RootParameterId = null
                    };

                    int rootParamId = await _parameterRepository.AddAsync(rootParam);

                    if (rootParamDto.ChildParameters != null && rootParamDto.ChildParameters.Any())
                    {
                        foreach (var childParamDto in rootParamDto.ChildParameters)
                        {
                            var childParam = new Parameter
                            {
                                ParameterGroupId = api.ParameterGroupId.Value,
                                Name = childParamDto.Name,
                                Type = childParamDto.Type,
                                IsRequired = childParamDto.IsRequired,
                                IsRootParameter = false,
                                RootParameterId = rootParamId
                            };

                            await _parameterRepository.AddAsync(childParam);
                        }
                    }
                }
            }

            return true;
        }

        public async Task<bool> DeleteApiAsync(int id)
        {
            var api = await _apiRepository.GetByIdAsync(id);
            if (api == null) return false;

            var deleted = await _apiRepository.DeleteAsync(id);
            if (deleted && api.ParameterGroupId.HasValue)
            {
                await _parameterRepository.DeleteByGroupIdAsync(api.ParameterGroupId.Value);
                await _parameterGroupRepository.DeleteAsync(api.ParameterGroupId.Value);
            }
            return deleted;
        }

        private static ApiDto MapToDto(Api api)
        {
            return new ApiDto
            {
                Id = api.Id,
                Title = api.Title,
                Resource = api.Resource,
                Method = api.Method,
                ApiKey = api.ApiKey,
                ParameterGroupId = api.ParameterGroupId
            };
        }

        private static Api MapToEntity(ApiDto apiDto)
        {
            return new Api
            {
                Id = apiDto.Id,
                Title = apiDto.Title,
                Resource = apiDto.Resource,
                Method = apiDto.Method,
                ApiKey = apiDto.ApiKey,
                ParameterGroupId = apiDto.ParameterGroupId
            };
        }
    }
}
