using System.Collections.Generic;

namespace apilab_svs.Application.DTOs
{
    public class CreateApiWithParametersDto
    {
        public string Title { get; set; } = string.Empty;
        public string Resource { get; set; } = string.Empty;
        public string Method { get; set; } = string.Empty;
        public string? ApiKey { get; set; }
        
        // A list of root parameters
        public List<CreateParameterDto> Parameters { get; set; } = new List<CreateParameterDto>();
    }

    public class CreateParameterDto
    {
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public bool IsRequired { get; set; }
        
        // Children parameters for nested structure
        public List<CreateParameterDto> ChildParameters { get; set; } = new List<CreateParameterDto>();
    }
}
