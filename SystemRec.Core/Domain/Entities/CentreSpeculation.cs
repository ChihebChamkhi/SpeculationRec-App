using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SystemRec.Core.Domain.Entities
{
    public class CentreSpeculation
    {
        [Key]
        public Guid Id { get; set; } 

        public bool IsActif { get; set; }

      
        public string Activation { get; set; }

        public Guid FKCentre { get; set; }

        [JsonIgnore]
        public virtual Centre? Centre { get; set; }

     
        public Guid FKSpeculation { get; set; }

        [JsonIgnore]
        public virtual Speculation? Speculation { get; set; }

        [JsonIgnore]
        public virtual ICollection<FicheReclamation> FichesReclamation { get; set; }

        public CentreSpeculation()
        {
            FichesReclamation = new HashSet<FicheReclamation>();
        }
    }
}
