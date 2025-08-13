namespace SystemRec.Api.DTOs
{
    public class MessagerieDto
    {
        public Guid Id { get; set; }
        public bool IsActif { get; set; }

        public Guid FKUtilisateur { get; set; }
        public string? UtilisateurNom { get; set; }

        public Guid FKSpeculation { get; set; }
        public string? SpeculationLabel { get; set; }
    }
}
