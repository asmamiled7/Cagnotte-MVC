
using Cagnotte.Models.MongoDB;
using Cagnotte.Repositories.Interfaces;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Cagnotte.Repositories
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly IMongoCollection<NotificationDocument> _notifications;

        public NotificationRepository(IMongoDatabase database)
        {
            _notifications = database
                .GetCollection<NotificationDocument>("Notifications");
        }

        // Ajouter une notification
        public async Task AjouterAsync(NotificationDocument notification)
        {
            await _notifications.InsertOneAsync(notification);
        }

        // Récupérer les notifications d'un utilisateur
        public async Task<List<NotificationDocument>> GetByUtilisateurIdAsync(
            int utilisateurId)
        {
            return await _notifications
                .Find(n => n.UtilisateurId == utilisateurId)
                .SortByDescending(n => n.DateCreation)
                .ToListAsync();
        }

        // Compter les notifications non lues
        public async Task<long> GetNombreNonLuesAsync(int utilisateurId)
        {
            return await _notifications.CountDocumentsAsync(
                n => n.UtilisateurId == utilisateurId && !n.EstLue
            );
        }

        // Marquer une notification comme lue
        public async Task<bool> MarquerCommeLueAsync(string id)
        {
            if (!ObjectId.TryParse(id, out _))
                return false;

            var filtre = Builders<NotificationDocument>.Filter
                .Eq(n => n.Id, id);

            var modification = Builders<NotificationDocument>.Update
                .Set(n => n.EstLue, true);

            var resultat = await _notifications.UpdateOneAsync(
                filtre,
                modification
            );

            return resultat.ModifiedCount > 0;
        }

        // Marquer toutes les notifications comme lues
        public async Task MarquerToutesCommeLuesAsync(int utilisateurId)
        {
            var filtre = Builders<NotificationDocument>.Filter.And(
                Builders<NotificationDocument>.Filter
                    .Eq(n => n.UtilisateurId, utilisateurId),
                Builders<NotificationDocument>.Filter
                    .Eq(n => n.EstLue, false)
            );

            var modification = Builders<NotificationDocument>.Update
                .Set(n => n.EstLue, true);

            await _notifications.UpdateManyAsync(filtre, modification);
        }

        // Supprimer une notification
        public async Task<bool> SupprimerAsync(string id)
        {
            if (!ObjectId.TryParse(id, out _))
                return false;

            var resultat = await _notifications.DeleteOneAsync(
                n => n.Id == id
            );

            return resultat.DeletedCount > 0;
        }

        // Supprimer plusieurs notifications d'un utilisateur
        public async Task<long> SupprimerPlusieursAsync(
            List<string> ids,
            int utilisateurId)
        {
            var idsValides = ids
                .Where(id => ObjectId.TryParse(id, out _))
                .ToList();

            if (!idsValides.Any())
                return 0;

            var filtre = Builders<NotificationDocument>.Filter.And(
                Builders<NotificationDocument>.Filter
                    .In(n => n.Id, idsValides),
                Builders<NotificationDocument>.Filter
                    .Eq(n => n.UtilisateurId, utilisateurId)
            );

            var resultat = await _notifications.DeleteManyAsync(filtre);

            return resultat.DeletedCount;
        }
    }
}
