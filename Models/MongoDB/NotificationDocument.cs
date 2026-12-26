
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Cagnotte.Models.MongoDB
{
    public class NotificationDocument
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public int UtilisateurId { get; set; }

        public int CagnotteId { get; set; }

        public string Type { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public DateTime DateCreation { get; set; } = DateTime.UtcNow;

        public bool EstLue { get; set; } = false;
    }
}
