
using System.ComponentModel.DataAnnotations;

namespace Cagnotte.Models
{
    public class Cagnotte
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Nom { get; set; } = string.Empty;

        public DateTime DateCreation { get; set; }

        public decimal MontantMensuel { get; set; }

        public decimal MontantTotal { get; set; }

        [Required]
        [StringLength(34)]
        public string RIB { get; set; } = string.Empty;

        // Propriétaire de la cagnotte
        public int ProprietaireId { get; set; }

        public Utilisateur Proprietaire { get; set; } = null!;

        // Participants de la cagnotte
        public ICollection<Participant> Participants { get; set; }
            = new List<Participant>();

        // Date limite initiale
        public DateTime DateLimite { get; set; }

        // Première date limite éventuellement choisie
        public DateTime? PremiereDateLimite { get; set; }
         // Gestion des cycles
        public int NumeroCycleEnCours { get; set; } = 1;

        // Clôture définitive lorsque tous les membres ont reçu leur tour
        public bool EstTerminee { get; set; } = false;

        public DateTime? DateCloture { get; set; }
    }
}
