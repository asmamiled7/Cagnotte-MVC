using System.ComponentModel.DataAnnotations;

namespace Cagnotte.ViewModels.Utilisateur;

public class UpdateEmailViewModel
{

        [Required(ErrorMessage = "Le nouvel email est obligatoire.")]
        [EmailAddress(ErrorMessage = "Format d'email invalide.")]
        public string NouvelEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
        [DataType(DataType.Password)]
        public string MotDePasse { get; set; } = string.Empty;

}
