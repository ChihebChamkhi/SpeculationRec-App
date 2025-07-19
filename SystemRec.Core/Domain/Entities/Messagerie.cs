using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace SystemRec.Core.Domain.Entities
{
    public class Messagerie
    {
        [Key]
        public Guid Id { get; set; } 

        public bool IsActif { get; set; }

 
        public Guid FKUtilisateur { get; set; }

        [JsonIgnore]
        public virtual Utilisateur? Utilisateur { get; set; }

 
        public Guid FKSpeculation { get; set; }

        [JsonIgnore]
        public virtual Speculation? Speculation { get; set; }
    }
}
