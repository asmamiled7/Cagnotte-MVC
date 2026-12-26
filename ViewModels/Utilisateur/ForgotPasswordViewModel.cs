using System.ComponentModel.DataAnnotations;

namespace Cagnotte.ViewModels.Utilisateur;

public class ForgotPasswordViewModel
{
     [Required(ErrorMessage = "L'email est obligatoire.")]
        [EmailAddress(ErrorMessage = "Format d'email invalide.")]
        public string Email { get; set; } = string.Empty;

}
