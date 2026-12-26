
using System.ComponentModel.DataAnnotations;

namespace Cagnotte.ViewModels.Virement
{
    public class ConfirmerVirementViewModel
    {
        [Required]
        public int CagnotteId { get; set; }

        [Required]
        public decimal Montant { get; set; }

        [Required]
        public int NumeroCycle { get; set; }

        [Required]
        public string RIBEmetteur { get; set; } = string.Empty;

        [Required]
        public string RIBDestinataire { get; set; } = string.Empty;

        public bool ConfirmePaiement { get; set; } = false;
    }
}
