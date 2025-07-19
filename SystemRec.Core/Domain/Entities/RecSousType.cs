using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace SystemRec.Core.Domain.Entities
{
    public class RecSousType
    {
        [Key]
        public Guid Id { get; set; } 
        public bool IsActif { get; set; }

        
        public Guid FKSousType { get; set; }

        [JsonIgnore]
        public virtual SousType? SousType { get; set; }

       
        public Guid FKTypeReclamation { get; set; }

        [JsonIgnore]
        public virtual TypeReclamation? TypeReclamation { get; set; }

        [JsonIgnore]
        public virtual ICollection<FicheReclamation> FichesReclamation { get; set; }

        public RecSousType()
        {
            FichesReclamation = new HashSet<FicheReclamation>();
        }
    }
}
