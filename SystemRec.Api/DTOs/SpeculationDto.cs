namespace SystemRec.Api.DTOs
{
    public class SpeculationDto
    {
        public Guid Id { get; set; }
        public bool IsActif { get; set; }

        public string Label { get; set; } 
        public string Code { get; set; } 

        public Guid FKUtilisateur { get; set; }
        public string? UtilisateurNomPrenom { get; set; }
    }
}
