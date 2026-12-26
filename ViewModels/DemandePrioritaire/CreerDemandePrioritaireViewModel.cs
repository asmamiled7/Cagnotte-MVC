
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Cagnotte.ViewModels.DemandePrioritaire
{
    public class CreerDemandePrioritaireViewModel
    {
        [Required(ErrorMessage = "La description est obligatoire.")]
        [StringLength(2000, ErrorMessage = "La description ne doit pas dépasser 2000 caractères.")]
        public string Description { get; set; } = string.Empty;

        // Le fichier est facultatif.
        public IFormFile? Fichier { get; set; }
    }
}
