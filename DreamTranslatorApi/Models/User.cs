namespace DreamTranslatorApi.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Email { get; set; } = null!;
        public string? PasswordHash { get; set; }
        public string? DisplayName { get; set; }
        public DateTime CreatedAt { get; set; }

        // Navigation properties
        public ICollection<Dream> Dreams { get; set; } = new List<Dream>();
    }
}