namespace SystemRec.Api.DTOs
{
    public class UsineDto
    {
        public Guid Id { get; set; }
        public bool IsActif { get; set; }
        public string NomUsine { get; set; }
        public Guid FKUtilisateur { get; set; }
        public string? UtilisateurNomPrenom { get; set; }
    }
}
