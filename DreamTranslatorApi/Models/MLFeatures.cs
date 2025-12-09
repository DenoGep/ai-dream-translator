namespace DreamTranslatorApi.Models
{
    public class MLFeatures
    {
        public int DreamId { get; set; }
        public int? WordCount { get; set; }
        public double? SentimentScore { get; set; }
        public int? ClusterLabel { get; set; }
        public string? TopicKeywords { get; set; }
        public DateTime LastUpdatedAt { get; set; }

        // Navigation property (1-1 ilişki)
        public Dream Dream { get; set; } = null!;
    }
}
