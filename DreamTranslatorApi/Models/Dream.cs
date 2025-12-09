namespace DreamTranslatorApi.Models
{
    public class Dream
    {
        public int DreamId { get; set; }
        public int UserId { get; set; }
        public string DreamText { get; set; } = null!;
        public string? LanguageCode { get; set; }
        public DateTime CreatedAt { get; set; }

        // Navigation properties
        public User User { get; set; } = null!;
        public ICollection<Interpretation> Interpretations { get; set; } = new List<Interpretation>();
        public MLFeatures? MLFeatures { get; set; }
    }
}
