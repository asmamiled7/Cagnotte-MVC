using System.ComponentModel.DataAnnotations;

namespace Cagnotte.ViewModels.Parrainage
{
    public class ConfirmerInvitationViewModel
    {
        [Required(ErrorMessage = "Le token est obligatoire.")]
        public string Token { get; set; } = string.Empty;
    }
}