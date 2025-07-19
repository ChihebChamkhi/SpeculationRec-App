using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace SystemRec.Core.Domain.Entities
{
    public class PieceJoint
    {

        [Key]
        public Guid Id { get; set; }

        public bool IsActif { get; set; } = false;


        public string NomFichier { get; set; }

        
        public string CheminFichier { get; set; }

       
        public Guid FKFicheReclamation { get; set; }
        public virtual FicheReclamation FicheReclamation { get; set; }

      
    }
}
