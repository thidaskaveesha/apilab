using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using apilab_svs.Application.DTOs;
using apilab_svs.Application.Interfaces;

using Microsoft.AspNetCore.Authorization;

namespace apilab_svs.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ApisController : ControllerBase
    {
        private readonly IApiService _apiService;
        private readonly IESBService _esbService;

        public ApisController(IApiService apiService, IESBService esbService)
        {
            _apiService = apiService;
            _esbService = esbService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<GetAllAPIs>>> GetAllApis()
        {
            var apis = await _apiService.GetAllApisAsync();
            return Ok(apis);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiDto>> GetApiById(int id)
        {
            var api = await _apiService.GetApiByIdAsync(id);
            if (api == null)
                return NotFound();

            return Ok(api);
        }

        [HttpGet("with-parameters/{id}")]
        public async Task<ActionResult<GetApiWithParametersDto>> GetApiWithParametersById(int id)
        {
            var api = await _apiService.GetApiWithParametersByIdAsync(id);
            if (api == null)
                return NotFound();

            return Ok(api);
        }

        [HttpGet("with-parameters")]
        public async Task<ActionResult<IEnumerable<GetApiWithParametersDto>>> GetAllApisWithParameters()
        {
            var apis = await _apiService.GetAllApisWithParametersAsync();
            return Ok(apis);
        }

        [HttpPost("with-parameters")]
        public async Task<ActionResult<int>> CreateApiWithParameters([FromBody] CreateApiWithParametersDto dto)
        {
            var apiId = await _apiService.CreateApiWithParametersAsync(dto);
            return CreatedAtAction(nameof(GetApiById), new { id = apiId }, new { Id = apiId });
        }

        [HttpPut("with-parameters/{id}")]
        public async Task<IActionResult> UpdateApiWithParameters(int id, [FromBody] UpdateApiWithParametersDto dto)
        {
            if (id != dto.Id)
                return BadRequest("ID mismatch");

            var result = await _apiService.UpdateApiWithParametersAsync(id, dto);
            if (!result)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("with-parameters/{id}")]
        public async Task<IActionResult> DeleteApiWithParameters(int id)
        {
            var result = await _apiService.DeleteApiAsync(id);
            if (!result)
                return NotFound();

            return NoContent();
        }

        [HttpPost("call-api")]
        public async Task<IActionResult> ExecuteApi([FromBody] ExecuteApiRequest request)
        {
            var apiDto = await _apiService.GetApiByIdAsync(request.ApiId);
            if (apiDto == null)
            {
                return NotFound(new { Status = "Error", Message = "API not found in database." });
            }

            var apiRecord = new apilab_svs.Domain.Entities.Api
            {
                Id = apiDto.Id,
                Title = apiDto.Title,
                Resource = apiDto.Resource,
                Method = apiDto.Method,
                ApiKey = apiDto.ApiKey,
                ParameterGroupId = apiDto.ParameterGroupId
            };

            var result = await _esbService.ExecuteApiAsync(request, apiRecord);
            return result.Status == "Success" ? Ok(result) : StatusCode(500, result);
        }
    }
}
