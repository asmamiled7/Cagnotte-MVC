
using Cagnotte.Models.MongoDB;
using Cagnotte.Repositories.Interfaces;
using MongoDB.Driver;
using MongoDB.Driver.GridFS;
using MongoDB.Bson;

namespace Cagnotte.Repositories
{
    public class FichierJointRepository : IFichierJointRepository
    {
        private readonly IMongoCollection<FichierJointDocument> _collection;
        private readonly GridFSBucket _gridFS;

        public FichierJointRepository(
            IMongoDatabase database)
        {
            _collection = database.GetCollection<FichierJointDocument>(
                "FichiersJoints");

            _gridFS = new GridFSBucket(database);
        }

        public async Task<FichierJointDocument> AjouterAsync(
            FichierJointDocument fichier, Stream contenu)
        {
            var options = new GridFSUploadOptions
            {
                Metadata = new BsonDocument
                {
                    { "DemandeId", fichier.DemandeId },
                    { "NomFichier", fichier.NomFichier }
                }
            };

            var gridFsId = await _gridFS.UploadFromStreamAsync(
                fichier.NomFichier, contenu, options);

            fichier.GridFsId = gridFsId.ToString();

            await _collection.InsertOneAsync(fichier);

            return fichier;
        }

        public async Task<FichierJointDocument?> GetByIdAsync(string id)
        {
            return await _collection.Find(f => f.Id == id)
                .FirstOrDefaultAsync();
        }

        public async Task<List<FichierJointDocument>> GetByDemandeIdAsync(
            int demandeId)
        {
            return await _collection.Find(f => f.DemandeId == demandeId)
                .ToListAsync();
        }

        public async Task<Stream?> TelechargerAsync(string gridFsId)
        {
            if (!ObjectId.TryParse(gridFsId, out var objectId))
                return null;

            try
            {
                var memoryStream = new MemoryStream();

                await _gridFS.DownloadToStreamAsync(
                    objectId, memoryStream);

                memoryStream.Position = 0;

                return memoryStream;
            }
            catch (GridFSFileNotFoundException)
            {
                return null;
            }
        }

        public async Task<bool> SupprimerAsync(string id)
        {
            var fichier = await GetByIdAsync(id);

            if (fichier == null)
                return false;

            if (ObjectId.TryParse(fichier.GridFsId, out var gridFsId))
            {
                await _gridFS.DeleteAsync(gridFsId);
            }

            await _collection.DeleteOneAsync(f => f.Id == id);

            return true;
        }
    }
}
