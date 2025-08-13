namespace SystemRec.Api.DTOs
{
    public class CentreSpeculationDto
    {
        public Guid Id { get; set; }
        public bool IsActif { get; set; }
        public string Activation { get; set; }

        public Guid FKCentre { get; set; }
        public string? CentreLabel { get; set; }

        public Guid FKSpeculation { get; set; }
        public string? SpeculationLabel { get; set; }
    }
}
