using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using SystemRec.Core.Domain.Enums;

namespace SystemRec.Core.Domain.Entities
{
    public class Utilisateur
    {
        [Key]
        
        public Guid Id { get; set; } 


        public bool IsActif { get; set; }

        
        [MaxLength(100)]
        public string NomPrenom { get; set; }

        
        [MaxLength(50)]
        public string Matricule { get; set; }

        
        [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d]{6,}$",
            ErrorMessage = "Le mot de passe est faible.")]
        public string Password { get; set; }

        
        public Role Role { get; set; }

        
        [EmailAddress]
        public string AdresseMessagerie { get; set; }

        [JsonIgnore]
        public virtual ICollection<Usine> Usines { get; set; }

        [JsonIgnore]
        public virtual ICollection<Messagerie> Messageries { get; set; }

        [JsonIgnore]
        public virtual ICollection<Speculation> Speculations { get; set; }

        public Utilisateur()
        {
            Usines = new HashSet<Usine>();
            Messageries = new HashSet<Messagerie>();
            Speculations = new HashSet<Speculation>();
        }


    }
}
