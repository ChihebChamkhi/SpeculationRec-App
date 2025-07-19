using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace SystemRec.Core.Domain.Entities
{
    public class Article
    {
        [Key]
        public Guid Id { get; set; }

        public bool IsActif { get; set; }

        
        public string? Label { get; set; }

      
        public Guid FKSpeculation { get; set; }

        [JsonIgnore]
        public virtual Speculation? Speculation { get; set; }
    }
}
