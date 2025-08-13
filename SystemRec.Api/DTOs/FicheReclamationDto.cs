namespace SystemRec.Api.DTOs
{
    public class FicheReclamationDto
    {
        public Guid Id { get; set; }
        public bool IsActif { get; set; }
        public int Lot { get; set; }
        public int Quantite { get; set; }
        public string Description { get; set; }
        public DateTime DateReclamation { get; set; }
        public DateTime Datecloture { get; set; }
        public DateTime Datereponsereclamat { get; set; }
        public DateTime Datereponsecommen { get; set; }
        public string ConsultReponse { get; set; }
        public DateTime Dateconsultationreponse { get; set; }
        public string Commentaireaudit { get; set; }
        public string Reponsereclamation { get; set; }
        public DateTime Datereception { get; set; }
        public int Numerocamion { get; set; }
        public int NumeroBatiment { get; set; }
        public string Respsaisie { get; set; }

      
        public Guid FKCentreSpeculation { get; set; }
        public string? CentreLabel { get; set; }

        public Guid FKRec_soustype { get; set; }
        public string? RecSousTypeLabel { get; set; }

        public Guid FKUsine { get; set; }
        public string? UsineName { get; set; }
    }
}
