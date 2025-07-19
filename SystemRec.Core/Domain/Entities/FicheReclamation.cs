using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SystemRec.Core.Domain.Entities
{
    public class FicheReclamation
    {
        [Key]
        public Guid Id { get; set; } 

        public bool IsActif { get; set; }


        public int Lot { get; set; }

        
        public int Quantite { get; set; }

        public string Description { get; set; }

        [Required, DataType(DataType.Date)]
        public DateTime DateReclamation { get; set; }

        [Required, DataType(DataType.Date)]
        public DateTime Datecloture { get; set; }

        [Required, DataType(DataType.Date)]
        public DateTime Datereponsereclamat { get; set; }

        [Required, DataType(DataType.Date)]
        public DateTime Datereponsecommen { get; set; }

  
        public string ConsultReponse { get; set; }

        [Required, DataType(DataType.Date)]
        public DateTime Dateconsultationreponse { get; set; }

   
        public string Commentaireaudit { get; set; }

   
        public string Reponsereclamation { get; set; }

        [Required, DataType(DataType.Date)]
        public DateTime Datereception { get; set; }

     
        public int Numerocamion { get; set; }

 
        public int NumeroBatiment { get; set; }


        public string Respsaisie { get; set; }

  
        public Guid FKCentreSpeculation { get; set; }

        [JsonIgnore]
        public virtual CentreSpeculation? CentreSpeculation { get; set; }

       
        public Guid FKRec_soustype { get; set; }

        [JsonIgnore]
        public virtual RecSousType? RecSousType { get; set; }

        public Guid FKUsine { get; set; }

        [JsonIgnore]
        public virtual Usine? Usine { get; set; }

        [JsonIgnore]
        public virtual ICollection<PieceJoint> PiecesJointes { get; set; }

        public FicheReclamation()
        {
            PiecesJointes = new HashSet<PieceJoint>();
        }
    }
}
