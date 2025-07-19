using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;


namespace SystemRec.Core.Domain.Entities
{
    public class Centre
    {
        [Key]
        public Guid Id { get; set; }

        public bool IsActif { get; set; }

     
        public string Label { get; set; }

   
        public string Code { get; set; }

        [JsonIgnore]
        public virtual ICollection<CentreSpeculation> CentresSpeculation { get; set; }

        public Centre()
        {
            CentresSpeculation = new HashSet<CentreSpeculation>();
        }
    }
}
