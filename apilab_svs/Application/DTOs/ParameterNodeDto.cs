using System.Collections.Generic;

namespace apilab_svs.Application.DTOs
{
    public class ParameterNodeDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public bool IsRequired { get; set; }
        
        public List<ParameterNodeDto> ChildParameters { get; set; } = new List<ParameterNodeDto>();
    }
}
