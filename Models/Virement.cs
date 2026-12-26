
using System.ComponentModel.DataAnnotations;

namespace Cagnotte.Models
{
    public class Virement
    {
        public int Id { get; set; }

        [Required]
        public int UtilisateurId { get; set; }

        public Utilisateur Utilisateur { get; set; } = null!;

        [Required]
        public int CagnotteId { get; set; }

        public Cagnotte Cagnotte { get; set; } = null!;

        [Required]
        public int NumeroCycle { get; set; } = 1;

        [Required]
        [StringLength(34)]
        public string RIBEmetteur { get; set; } = string.Empty;

        [Required]
        [StringLength(34)]
        public string RIBDestinataire { get; set; } = string.Empty;

        [Required]
        public decimal Montant { get; set; }

        [Required]
        [StringLength(30)]
        public string Statut { get; set; } = "Réussi";

        [Required]
        [StringLength(30)]
        public string TypeVirement { get; set; } = "Virement";

        public DateTime PeriodeConcernee { get; set; } = DateTime.UtcNow;

        public DateTime DateVirement { get; set; } = DateTime.UtcNow;
    }
}
