using System.Collections.Generic;

namespace apilab_svs.Application.DTOs
{
    public class UpdateApiWithParametersDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Resource { get; set; } = string.Empty;
        public string Method { get; set; } = string.Empty;
        public string? ApiKey { get; set; }
        
        // A list of root parameters to replace existing ones
        public List<CreateParameterDto> Parameters { get; set; } = new List<CreateParameterDto>();
    }
}
