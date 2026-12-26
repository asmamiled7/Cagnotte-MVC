
using System.ComponentModel.DataAnnotations;

namespace Cagnotte.Models
{
    public class DemandePrioritaire
    {
        public int Id { get; set; }

        [Required]
        public int UtilisateurId { get; set; }

        [Required]
        public int CagnotteId { get; set; }

        [Required]
        public string Description { get; set; } = string.Empty;

        public DateTime DateSoumission { get; set; } = DateTime.UtcNow;

        public bool EstApprouvee { get; set; } = false;

        public ICollection<Vote> Votes { get; set; } = new List<Vote>();

        
    }
}
