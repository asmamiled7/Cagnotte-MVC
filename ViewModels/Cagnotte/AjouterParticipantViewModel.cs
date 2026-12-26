using System.ComponentModel.DataAnnotations;

namespace Cagnotte.ViewModels.Cagnotte
{
    public class AjouterParticipantViewModel
    {
        [Required(ErrorMessage = "L'adresse e-mail est obligatoire.")]
        [EmailAddress(ErrorMessage = "Veuillez saisir une adresse e-mail valide.")]
        [Display(Name = "Adresse e-mail du participant")]
        public string Email { get; set; } = string.Empty;
    }
}