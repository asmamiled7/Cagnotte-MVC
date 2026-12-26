using System.ComponentModel.DataAnnotations;

namespace Cagnotte.ViewModels.Cagnotte
{
    public class CreateCagnotteViewModel
    {
        [Required(ErrorMessage = "Le nom de la cagnotte est obligatoire.")]
        [StringLength(150, ErrorMessage = "Le nom ne doit pas dépasser 150 caractères.")]
        [Display(Name = "Nom de la cagnotte")]
        public string Nom { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le montant mensuel est obligatoire.")]
        [Range(typeof(decimal), "1", "1000000",
            ErrorMessage = "Le montant mensuel doit être supérieur à 0.")]
        [Display(Name = "Montant mensuel (DT)")]
        public decimal MontantMensuel { get; set; }

        [Required(ErrorMessage = "Le RIB est obligatoire.")]
        [StringLength(34, ErrorMessage = "Le RIB ne doit pas dépasser 34 caractères.")]
        [Display(Name = "RIB")]
        public string RIB { get; set; } = string.Empty;

        [Display(Name = "Première date limite (facultative)")]
        [DataType(DataType.Date)]
        public DateTime? PremiereDateLimite { get; set; }
    }
}