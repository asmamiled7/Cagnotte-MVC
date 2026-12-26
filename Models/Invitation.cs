
using System.ComponentModel.DataAnnotations;

namespace Cagnotte.Models
{
    public class Invitation
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Token { get; set; } = string.Empty;

        public int CagnotteId { get; set; }

        public Cagnotte Cagnotte { get; set; } = null!;

        public int ParrainId { get; set; }

        public Utilisateur Parrain { get; set; } = null!;

        
        [EmailAddress]
        [StringLength(150)]
        public string? EmailInvite { get; set; } 

        public bool EstUtilise { get; set; } = false;

        public DateTime DateExpiration { get; set; }

        public DateTime DateCreation { get; set; } = DateTime.UtcNow;
    }
}
