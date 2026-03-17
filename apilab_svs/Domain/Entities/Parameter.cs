namespace apilab_svs.Domain.Entities
{
    public class Parameter
    {
        public int Id { get; set; }
        public int ParameterGroupId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public bool IsRequired { get; set; }
        public bool IsRootParameter { get; set; }
        public int? RootParameterId { get; set; }
    }
}
