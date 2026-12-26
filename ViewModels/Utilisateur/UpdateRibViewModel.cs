using System.ComponentModel.DataAnnotations;

namespace Cagnotte.ViewModels.Utilisateur;

public class UpdateRibViewModel
{
     [Required(ErrorMessage = "Le nouveau RIB est obligatoire.")]
        [StringLength(34, MinimumLength = 6,
            ErrorMessage = "Le RIB doit contenir entre 6 et 34 caractères.")]
        public string NouveauRib { get; set; } = string.Empty;

}
