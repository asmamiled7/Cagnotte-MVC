using System.ComponentModel.DataAnnotations;

namespace Cagnotte.ViewModels.Parrainage
{
    public class InvitationViewModel
    {
        
        [EmailAddress(ErrorMessage = "Veuillez saisir une adresse e-mail valide.")]
        [StringLength(150)]
        [Display(Name = "Adresse e-mail du filleul")]
        public string EmailInvite { get; set; } = string.Empty;

        [Required]
        public int CagnotteId { get; set; }
    }
}