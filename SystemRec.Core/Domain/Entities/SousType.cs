using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SystemRec.Core.Domain.Entities
{
    public class SousType
    {
        [Key]
        public Guid Id { get; set; } 

        public bool IsActif { get; set; }

    
        public string Label { get; set; }

        [JsonIgnore]
        public virtual ICollection<RecSousType> RecSousTypes { get; set; }

        public SousType()
        {
            RecSousTypes = new HashSet<RecSousType>();
        }
    }
}
