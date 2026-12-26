
using Cagnotte.Models;
using Cagnotte.Models.Data;
using Cagnotte.Models.MongoDB;
using Cagnotte.Repositories.Interfaces;
using Cagnotte.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Cagnotte.Services
{
    public class DemandePrioritaireService : IDemandePrioritaireService
    {
        private readonly IDemandePrioritaireRepository _demandeRepository;
        private readonly IFichierJointRepository _fichierRepository;
        private readonly CagnotteDbContext _context;

        private const long TailleMaxFichier = 10 * 1024 * 1024;

        private static readonly Dictionary<string, string[]> FormatsAutorises =
            new(StringComparer.OrdinalIgnoreCase)
            {
                [".pdf"] = new[] { "application/pdf" },
                [".jpg"] = new[] { "image/jpeg" },
                [".jpeg"] = new[] { "image/jpeg" },
                [".png"] = new[] { "image/png" },
                [".docx"] = new[]
                {
                    "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
                }
            };

        public DemandePrioritaireService(
            IDemandePrioritaireRepository demandeRepository,
            IFichierJointRepository fichierRepository,
            CagnotteDbContext context)
        {
            _demandeRepository = demandeRepository;
            _fichierRepository = fichierRepository;
            _context = context;
        }

        private async Task<bool> EstMembreActifAsync(
            int cagnotteId,
            int utilisateurId)
        {
            var cagnotte = await _context.Cagnottes
                .Include(c => c.Participants)
                .FirstOrDefaultAsync(c => c.Id == cagnotteId);

            if (cagnotte == null)
                return false;

            if (cagnotte.ProprietaireId == utilisateurId)
                return true;

            return cagnotte.Participants.Any(p =>
                p.UtilisateurId == utilisateurId &&
                !p.EstExclu);
        }

        private static void ValiderFichier(IFormFile fichier)
        {
            if (fichier.Length == 0)
                throw new InvalidOperationException(
                    "Le fichier sélectionné est vide.");

            if (fichier.Length > TailleMaxFichier)
                throw new InvalidOperationException(
                    "La taille du fichier ne doit pas dépasser 10 Mo.");

            string extension = Path.GetExtension(fichier.FileName);

            if (!FormatsAutorises.TryGetValue(
                extension, out var typesMimeAutorises))
            {
                throw new InvalidOperationException(
                    "Format non autorisé. Formats acceptés : PDF, JPG, JPEG, PNG et DOCX.");
            }

            if (!typesMimeAutorises.Contains(
                fichier.ContentType,
                StringComparer.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Le type du fichier sélectionné n'est pas valide.");
            }
        }

        public async Task<DemandePrioritaire> CreerDemandeAsync(
            int cagnotteId,
            int utilisateurId,
            string description,
            IFormFile? fichier)
        {
            if (string.IsNullOrWhiteSpace(description))
                throw new InvalidOperationException(
                    "La description de la demande est obligatoire.");

            if (fichier != null)
                ValiderFichier(fichier);

            var cagnotte = await _context.Cagnottes
                .FirstOrDefaultAsync(c => c.Id == cagnotteId);

            if (cagnotte == null)
                throw new InvalidOperationException(
                    "Cagnotte introuvable.");

            if (cagnotte.EstTerminee)
                throw new InvalidOperationException(
                    "Cette cagnotte est terminée.");

            bool estMembre = await EstMembreActifAsync(
                cagnotteId, utilisateurId);

            if (!estMembre)
                throw new UnauthorizedAccessException(
                    "Vous n'êtes pas membre actif de cette cagnotte.");

            bool aDejaRecu = await _context.Distributions.AnyAsync(
                d => d.CagnotteId == cagnotteId &&
                     d.BeneficiaireId == utilisateurId);

            if (aDejaRecu)
                throw new InvalidOperationException(
                    "Vous avez déjà reçu votre tour. Vous ne pouvez plus soumettre de demande prioritaire.");

            bool existeDeja = await _demandeRepository.ExisteDemandeAsync(
                cagnotteId, utilisateurId);

            if (existeDeja)
                throw new InvalidOperationException(
                    "Vous avez déjà soumis une demande prioritaire pour cette cagnotte.");

            var demande = new DemandePrioritaire
            {
                CagnotteId = cagnotteId,
                UtilisateurId = utilisateurId,
                Description = description.Trim(),
                DateSoumission = DateTime.UtcNow,
                EstApprouvee = false
            };

            // 1. Enregistrer d'abord la demande dans SQL Server.
            demande = await _demandeRepository.AjouterAsync(demande);

            // 2. Si un fichier est fourni, l'enregistrer dans MongoDB.
            if (fichier != null)
            {
                var document = new FichierJointDocument
                {
                    DemandeId = demande.Id,
                    UtilisateurId = utilisateurId,
                    NomFichier = Path.GetFileName(fichier.FileName),
                    TypeMime = fichier.ContentType,
                    DateAjout = DateTime.UtcNow
                };

                await using var stream = fichier.OpenReadStream();

                await _fichierRepository.AjouterAsync(
                    document,
                    stream);
            }

            return demande;
        }

        public async Task<List<DemandePrioritaire>>
            GetDemandesByCagnotteAsync(int cagnotteId)
        {
            return await _demandeRepository
                .GetByCagnotteIdAsync(cagnotteId);
        }

        public async Task<DemandePrioritaire?>
            GetDemandeByIdAsync(int demandeId)
        {
            return await _demandeRepository.GetByIdAsync(demandeId);
        }

        public async Task<Vote> VoterAsync(
            int demandeId,
            int utilisateurId,
            bool estAccepte)
        {
            var demande = await _demandeRepository.GetByIdAsync(demandeId);

            if (demande == null)
                throw new InvalidOperationException(
                    "Demande prioritaire introuvable.");

            var cagnotte = await _context.Cagnottes
                .FirstOrDefaultAsync(c => c.Id == demande.CagnotteId);

            if (cagnotte == null)
                throw new InvalidOperationException(
                    "Cagnotte introuvable.");

            if (cagnotte.EstTerminee)
                throw new InvalidOperationException(
                    "Cette cagnotte est terminée.");

            if (demande.EstApprouvee)
                throw new InvalidOperationException(
                    "Cette demande a déjà atteint le seuil d'approbation.");

            bool estMembre = await EstMembreActifAsync(
                demande.CagnotteId, utilisateurId);

            if (!estMembre)
                throw new UnauthorizedAccessException(
                    "Seuls les membres actifs peuvent voter.");

            bool aDejaVote = await _context.Votes.AnyAsync(
                v => v.DemandeId == demandeId &&
                     v.UtilisateurId == utilisateurId);

            if (aDejaVote)
                throw new InvalidOperationException(
                    "Vous avez déjà voté pour cette demande.");

            var cagnotteAvecParticipants = await _context.Cagnottes
                .Include(c => c.Participants)
                .FirstOrDefaultAsync(c => c.Id == demande.CagnotteId);

            var membresActifs = cagnotteAvecParticipants!
                .Participants
                .Where(p => !p.EstExclu)
                .Select(p => p.UtilisateurId)
                .Append(cagnotteAvecParticipants.ProprietaireId)
                .Distinct()
                .ToList();

            var vote = new Vote
            {
                DemandeId = demandeId,
                UtilisateurId = utilisateurId,
                EstAccepte = estAccepte,
                DateVote = DateTime.UtcNow
            };

            await _context.Votes.AddAsync(vote);

            int votesFavorables = demande.Votes.Count(v =>
                v.EstAccepte &&
                membresActifs.Contains(v.UtilisateurId));

            if (estAccepte)
                votesFavorables++;

            double pourcentage = membresActifs.Count == 0
                ? 0
                : (double)votesFavorables / membresActifs.Count * 100;

            if (pourcentage >= 70)
                demande.EstApprouvee = true;

            await _demandeRepository.SaveChangesAsync();

            return vote;
        }
   
   
    
public async Task<List<FichierJointDocument>> GetFichiersByDemandeAsync(
    int demandeId,
    int utilisateurId)
{
    // Vérifier que la demande existe.
    var demande = await _demandeRepository.GetByIdAsync(demandeId);

    if (demande == null)
        throw new InvalidOperationException(
            "Demande prioritaire introuvable.");

    // Vérifier que l'utilisateur est membre actif de la cagnotte.
    bool estMembre = await EstMembreActifAsync(
        demande.CagnotteId,
        utilisateurId);

    if (!estMembre)
        throw new UnauthorizedAccessException(
            "Vous n'avez pas accès aux fichiers de cette demande.");

    // Récupérer les fichiers depuis MongoDB.
    return await _fichierRepository.GetByDemandeIdAsync(demandeId);
}

public async Task<(FichierJointDocument Fichier, Stream Contenu)?>
    TelechargerFichierAsync(string fichierId, int utilisateurId)
{
    // Récupérer les informations du fichier depuis MongoDB.
    var fichier = await _fichierRepository.GetByIdAsync(fichierId);

    if (fichier == null)
        return null;

    // Vérifier que la demande associée existe.
    var demande = await _demandeRepository.GetByIdAsync(
        fichier.DemandeId);

    if (demande == null)
        return null;

    // Vérifier que l'utilisateur est membre actif.
    bool estMembre = await EstMembreActifAsync(
        demande.CagnotteId,
        utilisateurId);

    if (!estMembre)
        throw new UnauthorizedAccessException(
            "Vous n'avez pas accès à ce fichier.");

    // Télécharger le contenu depuis GridFS.
    var contenu = await _fichierRepository.TelechargerAsync(
        fichier.GridFsId);

    if (contenu == null)
        return null;

    return (fichier, contenu);
}
   
    }
}
