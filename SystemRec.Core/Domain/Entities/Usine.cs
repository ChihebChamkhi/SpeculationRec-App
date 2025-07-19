using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace SystemRec.Core.Domain.Entities
{
    public class Usine
    {
        [Key]
        public Guid Id { get; set; } 

        public bool IsActif { get; set; }

     
        public string NomUsine { get; set; }

     
        public Guid FKUtilisateur { get; set; }

        [JsonIgnore]
        public virtual Utilisateur? Utilisateur { get; set; }

        [JsonIgnore]
        public virtual ICollection<FicheReclamation> FichesReclamation { get; set; }

        public Usine()
        {
            FichesReclamation = new HashSet<FicheReclamation>();
        }
    }
}
