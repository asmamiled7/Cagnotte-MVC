using System.ComponentModel.DataAnnotations;

namespace Cagnotte.ViewModels.Utilisateur;

public class VerifierEmailViewModel
{
  [Required]
  [EmailAddress]
   public string Email { get; set; } = string.Empty;
}
