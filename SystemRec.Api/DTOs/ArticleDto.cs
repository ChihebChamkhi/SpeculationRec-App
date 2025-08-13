namespace SystemRec.Api.DTOs
{
    public class ArticleDto
    {
        public Guid Id { get; set; }
        public string Label { get; set; }
        public bool IsActif { get; set; }

 
        public Guid FKSpeculation { get; set; }
        public string? SpeculationLabel { get; set; }
    }
}

