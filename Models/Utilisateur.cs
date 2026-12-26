using System.ComponentModel.DataAnnotations;

namespace Cagnotte.Models;

public class Utilisateur
{
     [Key]
        public int UtilisateurId { get; set; }

        [Required]
        [StringLength(100)]
        public string Nom { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Prenom { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [StringLength(34)]
        public string? RIB { get; set; }

        [Required]
        public string MotDePasseHash { get; set; } = string.Empty;

}
