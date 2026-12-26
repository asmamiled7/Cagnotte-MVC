using System.ComponentModel.DataAnnotations;

namespace Cagnotte.ViewModels.Utilisateur;

public class RegisterViewModel
{
 [Required(ErrorMessage = "Le nom est obligatoire.")]
        [StringLength(100)]
        public string Nom { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le prénom est obligatoire.")]
        [StringLength(100)]
        public string Prenom { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'email est obligatoire.")]
        [EmailAddress(ErrorMessage = "Le format de l'email est invalide.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le RIB est obligatoire.")]
        [StringLength(34, MinimumLength = 6,
            ErrorMessage = "Le RIB doit contenir entre 6 et 34 caractères.")]
        public string RIB { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
        [MinLength(6, ErrorMessage = "Le mot de passe doit contenir au moins 6 caractères.")]
        [DataType(DataType.Password)]
        public string MotDePasse { get; set; } = string.Empty;

        [Required(ErrorMessage = "Veuillez confirmer le mot de passe.")]
        [Compare(nameof(MotDePasse),
            ErrorMessage = "Les mots de passe ne correspondent pas.")]
        [DataType(DataType.Password)]
        public string ConfirmerMotDePasse { get; set; } = string.Empty;

        public string? Token { get; set; }

}
