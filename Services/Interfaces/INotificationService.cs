
using Cagnotte.Models.MongoDB;

namespace Cagnotte.Services.Interfaces
{
    public interface INotificationService
    {
        // Envoyer une notification à un utilisateur
        Task EnvoyerAsync(
            int utilisateurId,
            int cagnotteId,
            string type,
            string? message = null
        );

        // Envoyer une notification à plusieurs utilisateurs
        Task EnvoyerAuxUtilisateursAsync(
            List<int> utilisateurIds,
            int cagnotteId,
            string type,
            string? message = null
        );

        // Récupérer les notifications d'un utilisateur
        Task<List<NotificationDocument>> GetByUtilisateurAsync(
            int utilisateurId
        );

        // Compter les notifications non lues
        Task<long> GetNombreNonLuesAsync(int utilisateurId);

        // Marquer une notification comme lue
        Task<bool> MarquerCommeLueAsync(
            string notificationId,
            int utilisateurId
        );

        // Marquer toutes les notifications comme lues
        Task MarquerToutesCommeLuesAsync(int utilisateurId);

        // Supprimer une notification
        Task<bool> SupprimerAsync(
            string notificationId,
            int utilisateurId
        );

        // Supprimer plusieurs notifications
        Task<long> SupprimerPlusieursAsync(
            List<string> notificationIds,
            int utilisateurId
        );
    }
}
