namespace DreamTranslatorApi.Models
{
    public class Interpretation
    {
        public int InterpretationId { get; set; }
        public int DreamId { get; set; }
        public string? ModelName { get; set; }
        public string InterpretationText { get; set; } = null!;
        public string? Emotion { get; set; }
        public string? MainSymbols { get; set; }
        public DateTime CreatedAt { get; set; }

        // Navigation property
        public Dream Dream { get; set; } = null!;
    }
}
