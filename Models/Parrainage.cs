
using System.ComponentModel.DataAnnotations;

namespace Cagnotte.Models
{
    public class Parrainage
    {
        [Key]
        public int Id { get; set; }

        public int ParrainId { get; set; }

        public Utilisateur Parrain { get; set; } = null!;

        public int InviteId { get; set; }

        public Utilisateur Invite { get; set; } = null!;

        public int CagnotteId { get; set; }

        public Cagnotte Cagnotte { get; set; } = null!;

        public DateTime DateParrainage { get; set; } = DateTime.UtcNow;
    }
}
