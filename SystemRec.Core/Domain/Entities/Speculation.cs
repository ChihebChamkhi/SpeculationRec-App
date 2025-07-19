using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace SystemRec.Core.Domain.Entities
{
    public class Speculation
    {
        [Key]
        public Guid Id { get; set; }

        public bool IsActif { get; set; }

       
        public string Label { get; set; }


        public string Code { get; set; }

        public Guid FKUtilisateur { get; set; }

        [JsonIgnore]
        public virtual Utilisateur? Utilisateur { get; set; }

        [JsonIgnore]
        public virtual ICollection<Article> Articles { get; set; }

        [JsonIgnore]
        public virtual ICollection<CentreSpeculation> CentresSpeculation { get; set; }

        [JsonIgnore]
        public virtual ICollection<Messagerie> Messageries { get; set; }

        public Speculation()
        {
            Articles = new HashSet<Article>();
            CentresSpeculation = new HashSet<CentreSpeculation>();
            Messageries = new HashSet<Messagerie>();
        }
    }
}
