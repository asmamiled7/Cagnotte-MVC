
using System.ComponentModel.DataAnnotations;

namespace Cagnotte.Models
{
    public class FichierJoint
    {
        public int Id { get; set; }

        public int DemandeId { get; set; }

        public DemandePrioritaire Demande { get; set; } = null!;

        [Required]
        public string NomFichier { get; set; } = string.Empty;

        [Required]
        public string TypeMime { get; set; } = string.Empty;

        [Required]
        public string UrlAcces { get; set; } = string.Empty;

        public DateTime DateAjout { get; set; } = DateTime.UtcNow;
    }
}
