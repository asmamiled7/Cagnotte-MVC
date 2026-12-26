using System.ComponentModel.DataAnnotations;

namespace Cagnotte.ViewModels.Utilisateur;

public class InvitationDataViewModel
{
     [Required]
        public int ParrainId { get; set; }

        [Required]
        public int CagnotteId { get; set; }

}
