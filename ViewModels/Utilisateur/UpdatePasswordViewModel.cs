using System.ComponentModel.DataAnnotations;

namespace Cagnotte.ViewModels.Utilisateur;

public class UpdatePasswordViewModel
{
    [Required(ErrorMessage = "L'ancien mot de passe est obligatoire.")]
        [DataType(DataType.Password)]
        public string AncienMotDePasse { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le nouveau mot de passe est obligatoire.")]
        [MinLength(6)]
        [DataType(DataType.Password)]
        public string NouveauMotDePasse { get; set; } = string.Empty;

        [Required]
        [Compare(nameof(NouveauMotDePasse),
            ErrorMessage = "Les mots de passe ne correspondent pas.")]
        [DataType(DataType.Password)]
        public string ConfirmerMotDePasse { get; set; } = string.Empty;

}
