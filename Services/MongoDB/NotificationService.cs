
using Cagnotte.Models.MongoDB;
using Cagnotte.Repositories.Interfaces;
using Cagnotte.Services.Interfaces;

namespace Cagnotte.Services
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _notificationRepository;

        public NotificationService(
            INotificationRepository notificationRepository)
        {
            _notificationRepository = notificationRepository;
        }

        // Envoyer une notification à un utilisateur
        public async Task EnvoyerAsync(
            int utilisateurId,
            int cagnotteId,
            string type,
            string? message = null)
        {
            if (utilisateurId <= 0)
                throw new ArgumentException("Utilisateur invalide.");

            if (cagnotteId <= 0)
                throw new ArgumentException("Cagnotte invalide.");

            if (string.IsNullOrWhiteSpace(type))
                throw new ArgumentException("Le type est obligatoire.");

            var notification = new NotificationDocument
            {
                UtilisateurId = utilisateurId,
                CagnotteId = cagnotteId,
                Type = type,
                Message = string.IsNullOrWhiteSpace(message)
                    ? GenererMessage(type)
                    : message,
                DateCreation = DateTime.UtcNow,
                EstLue = false
            };

            await _notificationRepository.AjouterAsync(notification);
        }

        // Envoyer une notification à plusieurs utilisateurs
        public async Task EnvoyerAuxUtilisateursAsync(
            List<int> utilisateurIds,
            int cagnotteId,
            string type,
            string? message = null)
        {
            if (utilisateurIds == null || !utilisateurIds.Any())
                throw new ArgumentException(
                    "La liste des utilisateurs est vide.");

            var utilisateursUniques = utilisateurIds
                .Where(id => id > 0)
                .Distinct()
                .ToList();

            foreach (var utilisateurId in utilisateursUniques)
            {
                await EnvoyerAsync(
                    utilisateurId,
                    cagnotteId,
                    type,
                    message
                );
            }
        }

        // Récupérer les notifications d'un utilisateur
        public async Task<List<NotificationDocument>> GetByUtilisateurAsync(
            int utilisateurId)
        {
            return await _notificationRepository
                .GetByUtilisateurIdAsync(utilisateurId);
        }

        // Compter les notifications non lues
        public async Task<long> GetNombreNonLuesAsync(int utilisateurId)
        {
            return await _notificationRepository
                .GetNombreNonLuesAsync(utilisateurId);
        }

        // Marquer une notification comme lue
        public async Task<bool> MarquerCommeLueAsync(
            string notificationId,
            int utilisateurId)
        {
            var notifications = await GetByUtilisateurAsync(utilisateurId);

            var existe = notifications.Any(n => n.Id == notificationId);

            if (!existe)
                return false;

            return await _notificationRepository
                .MarquerCommeLueAsync(notificationId);
        }

        // Marquer toutes les notifications comme lues
        public async Task MarquerToutesCommeLuesAsync(int utilisateurId)
        {
            await _notificationRepository
                .MarquerToutesCommeLuesAsync(utilisateurId);
        }

        // Supprimer une notification
        public async Task<bool> SupprimerAsync(
            string notificationId,
            int utilisateurId)
        {
            var notifications = await GetByUtilisateurAsync(utilisateurId);

            var existe = notifications.Any(n => n.Id == notificationId);

            if (!existe)
                return false;

            return await _notificationRepository
                .SupprimerAsync(notificationId);
        }

        // Supprimer plusieurs notifications
        public async Task<long> SupprimerPlusieursAsync(
            List<string> notificationIds,
            int utilisateurId)
        {
            return await _notificationRepository
                .SupprimerPlusieursAsync(notificationIds, utilisateurId);
        }

        // Générer automatiquement les messages
        private string GenererMessage(string type)
        {
            return type.ToLowerInvariant() switch
            {
                "virement" =>
                    "N'oubliez pas d'effectuer votre virement mensuel.",

                "ajoutparticipant" =>
                    "Un nouveau participant a été ajouté à votre cagnotte.",

                "distribution" =>
                    "La distribution de votre cagnotte a été effectuée.",

                "demandepriorite" =>
                    "Une nouvelle demande prioritaire a été soumise.",

                _ =>
                    "Vous avez reçu une nouvelle notification concernant votre cagnotte."
            };
        }
    }
}
