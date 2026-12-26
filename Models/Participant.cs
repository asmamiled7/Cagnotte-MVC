
using System.ComponentModel.DataAnnotations;

namespace Cagnotte.Models
{
    public class Participant
    {
        [Key]
        public int ParticipantId { get; set; }

        // Clé étrangère vers Utilisateur
        public int UtilisateurId { get; set; }

        public Utilisateur Utilisateur { get; set; } = null!;

        // Clé étrangère vers Cagnotte
        public int CagnotteId { get; set; }

        public Cagnotte Cagnotte { get; set; } = null!;

        public DateTime DateParticipation { get; set; } = DateTime.Now;

        [Required]
        [StringLength(50)]
        public string Role { get; set; } = "Participant";

        public bool EstExclu { get; set; } = false;
    }
}
