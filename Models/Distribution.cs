
using System.ComponentModel.DataAnnotations;

namespace Cagnotte.Models
{
    public class Distribution
    {
        public int Id { get; set; }

        [Required]
        public int CagnotteId { get; set; }

        public Cagnotte Cagnotte { get; set; } = null!;

        [Required]
        public int BeneficiaireId { get; set; }

        public Utilisateur Beneficiaire { get; set; } = null!;

        [Required]
        public decimal Montant { get; set; }

        public DateTime DateDistribution { get; set; } = DateTime.UtcNow;

        public DateTime PeriodeConcernee { get; set; } = DateTime.UtcNow;

        public bool ParPriorite { get; set; }

        [Required]
        public int NumeroCycle { get; set; } = 1;
    }
}
