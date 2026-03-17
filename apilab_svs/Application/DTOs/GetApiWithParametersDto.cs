using System.Collections.Generic;

namespace apilab_svs.Application.DTOs
{
    public class GetApiWithParametersDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Resource { get; set; } = string.Empty;
        public string Method { get; set; } = string.Empty;
       // public string? ApiKey { get; set; }
        public int? ParameterGroupId { get; set; }
        
        public List<ParameterNodeDto> Parameters { get; set; } = new List<ParameterNodeDto>();
    }
}
