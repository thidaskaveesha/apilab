namespace apilab_svs.Domain.Entities
{
    public class Api
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Resource { get; set; } = string.Empty;
        public string Method { get; set; } = string.Empty;
        public string? ApiKey { get; set; }
        public int? ParameterGroupId { get; set; }
    }
}
