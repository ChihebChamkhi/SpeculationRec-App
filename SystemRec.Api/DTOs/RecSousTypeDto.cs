namespace SystemRec.Api.DTOs
{
    public class RecSousTypeDto
    {
        public Guid Id { get; set; }
        public bool IsActif { get; set; }

        public Guid FKSousType { get; set; }
        public string? SousTypeLabel { get; set; }

        public Guid FKTypeReclamation { get; set; }
        public string? TypeReclamationLabel { get; set; }
    }
}
