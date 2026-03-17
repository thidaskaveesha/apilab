namespace apilab_svs.Domain.Entities
{
    public class User
    {
        public string Username { get; set; }
        public string Department { get; set; }
        public string UserRole { get; set; }
        public bool IsActive { get; set; }
    }
}
