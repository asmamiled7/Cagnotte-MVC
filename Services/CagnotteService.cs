using Cagnotte.Models;
using Cagnotte.Repositories.Interfaces;
using Cagnotte.Services.Interfaces;
using Cagnotte.ViewModels.Cagnotte;


namespace Cagnotte.Services
{
    public class CagnotteService : ICagnotteService
    {
        private readonly ICagnotteRepository _repository;
        private readonly IDateLimiteService _dateLimiteService;
        private readonly IUtilisateurRepository _utilisateurRepository;

        public CagnotteService(
            ICagnotteRepository repository,
            IDateLimiteService dateLimiteService,
            IUtilisateurRepository utilisateurRepository)
        {
            _repository = repository;
            _dateLimiteService = dateLimiteService;
            _utilisateurRepository = utilisateurRepository;
        }

        public async Task<(bool Success, string Message, int? CagnotteId)>
            CreerCagnotteAsync(
                CreateCagnotteViewModel model,
                int proprietaireId)
        {
            // Vérifier le montant
            if (model.MontantMensuel <= 0)
            {
                return (false, "Le montant mensuel doit être supérieur à zéro.", null);
            }

            // Date de création
            DateTime dateCreation = DateTime.Now;

            // Vérifier la première date limite personnalisée
            if (model.PremiereDateLimite.HasValue &&
                model.PremiereDateLimite.Value.Date <= dateCreation.Date)
            {
                return (false,
                    "La première date limite doit être postérieure à la date de création.",
                    null);
            }

            // Calculer la date limite du premier mois
            DateTime dateLimite = _dateLimiteService.CalculerDateLimite(
                dateCreation,
                dateCreation.Month,
                dateCreation.Year,
                model.PremiereDateLimite);

            // Créer la cagnotte
            var cagnotte = new Cagnotte.Models.Cagnotte
            {
                Nom = model.Nom.Trim(),
                DateCreation = dateCreation,
                MontantMensuel = model.MontantMensuel,
                MontantTotal = model.MontantMensuel,
                RIB = model.RIB.Trim(),
                ProprietaireId = proprietaireId,
                DateLimite = dateLimite,
                PremiereDateLimite = model.PremiereDateLimite
            };

            // Enregistrer dans SQL Server
            await _repository.AddAsync(cagnotte);
            await _repository.SaveChangesAsync();

            return (true, "Votre cagnotte a été créée avec succès.", cagnotte.Id);
        }

        public async Task<List<Cagnotte.Models.Cagnotte>>
            GetCagnottesByUtilisateurAsync(int utilisateurId)
        {
            return await _repository.GetByUtilisateurIdAsync(utilisateurId);
        }

        public async Task<Cagnotte.Models.Cagnotte?>
            GetCagnotteByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }
        public async Task<bool> RecalculerMontantTotalAsync(int cagnotteId)
{
    var cagnotte = await _repository.GetByIdAsync(cagnotteId);

    if (cagnotte == null)
        return false;

    int nombreParticipants = cagnotte.Participants
        .Count(p => !p.EstExclu);

    int nombreTotalMembres = nombreParticipants + 1;

    cagnotte.MontantTotal =
        cagnotte.MontantMensuel * nombreTotalMembres;

    await _repository.SaveChangesAsync();

    return true;
}
     public async Task<(bool Success, string Message)> AjouterParticipantAsync(
    int cagnotteId,
    int proprietaireId,
    string email)
{
    // 1. Vérifier que la cagnotte existe
    var cagnotte = await _repository.GetByIdAsync(cagnotteId);

    if (cagnotte == null)
        return (false, "Cette cagnotte n'existe pas.");

    // 2. Vérifier que l'utilisateur connecté est le propriétaire
    if (cagnotte.ProprietaireId != proprietaireId)
        return (false, "Seul le propriétaire peut ajouter un participant.");

    // 3. Rechercher l'utilisateur par son e-mail
    var utilisateur = await _utilisateurRepository.GetByEmailAsync(email);

    if (utilisateur == null)
        return (false, "Aucun compte ne correspond à cette adresse e-mail.");

    // 4. Empêcher le propriétaire de s'ajouter lui-même
    if (utilisateur.UtilisateurId == proprietaireId)
        return (false, "Vous êtes déjà propriétaire de cette cagnotte.");

    // 5. Vérifier si cet utilisateur est déjà enregistré
    var participantExistant = cagnotte.Participants
        .FirstOrDefault(p => p.UtilisateurId == utilisateur.UtilisateurId);

    if (participantExistant != null)
    {
        if (!participantExistant.EstExclu)
            return (false, "Cet utilisateur participe déjà à la cagnotte.");

        // Réactiver un ancien participant exclu
        participantExistant.EstExclu = false;
        participantExistant.DateParticipation = DateTime.Now;
    }
    else
    {
        // 6. Créer le nouveau participant
        var participant = new Participant
        {
            UtilisateurId = utilisateur.UtilisateurId,
            CagnotteId = cagnotteId,
            DateParticipation = DateTime.Now,
            Role = "Participant",
            EstExclu = false
        };

        await _repository.AddParticipantAsync(participant);
    }

    // 7. Enregistrer les modifications
    await _repository.SaveChangesAsync();

    // 8. Recalculer le montant total
    await RecalculerMontantTotalAsync(cagnotteId);

    return (true, "Le participant a été ajouté avec succès.");
}    
     public async Task<(bool Success, string Message)> ExclureParticipantAsync(
    int cagnotteId,
    int participantId,
    int proprietaireId)
{
    // 1. Récupérer la cagnotte et ses participants
    var cagnotte = await _repository.GetByIdAsync(cagnotteId);

    if (cagnotte == null)
        return (false, "Cette cagnotte n'existe pas.");

    // 2. Vérifier le propriétaire
    if (cagnotte.ProprietaireId != proprietaireId)
        return (false, "Seul le propriétaire peut exclure un participant.");

    // 3. Rechercher le participant dans cette cagnotte
    var participant = cagnotte.Participants
        .FirstOrDefault(p => p.ParticipantId == participantId);

    if (participant == null)
        return (false, "Ce participant n'existe pas dans cette cagnotte.");

    if (participant.EstExclu)
        return (false, "Ce participant est déjà exclu.");

    // 4. Exclure le participant
    participant.EstExclu = true;

    await _repository.SaveChangesAsync();

    // 5. Recalculer le montant total
    await RecalculerMontantTotalAsync(cagnotteId);

    return (true, "Le participant a été exclu avec succès.");
}
    
    public async Task<(bool Success, string Message)> AjouterFilleulAsync(
    int cagnotteId,
    int parrainId,
    int inviteId)
{
    // 1. Récupérer la cagnotte
    var cagnotte = await _repository.GetByIdAsync(cagnotteId);

    if (cagnotte == null)
        return (false, "Cette cagnotte n'existe pas.");

    // 2. Vérifier que le parrain est propriétaire ou participant actif
    bool estProprietaire = cagnotte.ProprietaireId == parrainId;

    bool estParticipant = cagnotte.Participants.Any(p =>
        p.UtilisateurId == parrainId && !p.EstExclu);

    if (!estProprietaire && !estParticipant)
        return (false, "Le parrain n'est pas membre de cette cagnotte.");

    // 3. Empêcher le parrain de s'inviter lui-même
    if (parrainId == inviteId)
        return (false, "Vous ne pouvez pas vous inviter vous-même.");

    // 4. Empêcher le propriétaire d'être ajouté une deuxième fois
    if (cagnotte.ProprietaireId == inviteId)
        return (false, "Cet utilisateur est déjà propriétaire de la cagnotte.");

    // 5. Vérifier si le filleul est déjà participant
    var participantExistant = cagnotte.Participants
        .FirstOrDefault(p => p.UtilisateurId == inviteId);

    if (participantExistant != null)
    {
        if (!participantExistant.EstExclu)
            return (false, "Cet utilisateur participe déjà à la cagnotte.");

        // Réactiver un ancien participant exclu
        participantExistant.EstExclu = false;
        participantExistant.DateParticipation = DateTime.UtcNow;
    }
    else
    {
        // 6. Ajouter un nouveau participant
        var participant = new Participant
        {
            UtilisateurId = inviteId,
            CagnotteId = cagnotteId,
            DateParticipation = DateTime.UtcNow,
            Role = "Participant",
            EstExclu = false
        };

        await _repository.AddParticipantAsync(participant);
    }

    // 7. Enregistrer et recalculer le montant total
    await _repository.SaveChangesAsync();

    await RecalculerMontantTotalAsync(cagnotteId);

    return (true, "Le filleul a été ajouté à la cagnotte avec succès.");
}
    
    }
}