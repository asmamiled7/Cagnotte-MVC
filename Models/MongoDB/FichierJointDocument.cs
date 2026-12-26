
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Cagnotte.Models.MongoDB
{
    public class FichierJointDocument
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public int DemandeId { get; set; }

        public int UtilisateurId { get; set; }

        public string NomFichier { get; set; } = string.Empty;

        public string TypeMime { get; set; } = string.Empty;

        public DateTime DateAjout { get; set; } = DateTime.UtcNow;

        [BsonRepresentation(BsonType.ObjectId)]
        public string GridFsId { get; set; } = string.Empty;
    }
}
