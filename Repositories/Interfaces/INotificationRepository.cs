
using Cagnotte.Models.MongoDB;

namespace Cagnotte.Repositories.Interfaces
{
    public interface INotificationRepository
    {
        // Ajouter une notification
        Task AjouterAsync(NotificationDocument notification);

        // Récupérer toutes les notifications d'un utilisateur
        Task<List<NotificationDocument>> GetByUtilisateurIdAsync(int utilisateurId);

        // Compter les notifications non lues
        Task<long> GetNombreNonLuesAsync(int utilisateurId);

        // Marquer une notification comme lue
        Task<bool> MarquerCommeLueAsync(string id);

        // Marquer toutes les notifications comme lues
        Task MarquerToutesCommeLuesAsync(int utilisateurId);

        // Supprimer une notification
        Task<bool> SupprimerAsync(string id);

        // Supprimer plusieurs notifications
        Task<long> SupprimerPlusieursAsync(List<string> ids, int utilisateurId);
    }
}
