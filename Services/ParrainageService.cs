
using Cagnotte.Models;
using Cagnotte.Repositories.Interfaces;
using Cagnotte.Services.Interfaces;
using Cagnotte.ViewModels.Parrainage;
using System.Security.Cryptography;
 

namespace Cagnotte.Services
{
    public class ParrainageService : IParrainageService
    {
        private readonly IParrainageRepository _parrainageRepository;
        private readonly IUtilisateurRepository _utilisateurRepository;
        private readonly ICagnotteService _cagnotteService;
        private readonly IEmailService _emailService;

        public ParrainageService(
            IParrainageRepository parrainageRepository,
            IUtilisateurRepository utilisateurRepository,
            ICagnotteService cagnotteService,
            IEmailService emailService)
        {
            _parrainageRepository = parrainageRepository;
            _utilisateurRepository = utilisateurRepository;
            _cagnotteService = cagnotteService;
            _emailService = emailService;
        }

        // 1. Envoyer une invitation
        public async Task<(bool Success, string Message, string? Lien)>
            EnvoyerInvitationAsync(
                InvitationViewModel model,
                int parrainId,
                string baseUrl,
                bool envoyerEmail)
        {
            var cagnotte = await _cagnotteService
                .GetCagnotteByIdAsync(model.CagnotteId);

            if (cagnotte == null)
                return (false, "Cette cagnotte n'existe pas.", null);

            // Vérifier que le parrain est membre actif
            bool estProprietaire = cagnotte.ProprietaireId == parrainId;

            bool estParticipant = cagnotte.Participants.Any(p =>
                p.UtilisateurId == parrainId && !p.EstExclu);

            if (!estProprietaire && !estParticipant)
                return (false, "Vous n'êtes pas membre de cette cagnotte.", null);

            // Récupérer le compte du parrain
            var parrain = await _utilisateurRepository.GetByIdAsync(parrainId);

            if (parrain == null)
                return (false, "Compte du parrain introuvable.", null);

            string emailInvite = model.EmailInvite.Trim();

            if (string.Equals(
                emailInvite,
                parrain.Email,
                StringComparison.OrdinalIgnoreCase))
            {
                return (false, "Vous ne pouvez pas vous inviter vous-même.", null);
            }

            // Vérifier si le filleul possède déjà un compte
            var invite = await _utilisateurRepository
                .GetByEmailAsync(emailInvite);

            if (invite != null)
            {
                bool dejaMembre =
                    invite.UtilisateurId == cagnotte.ProprietaireId ||
                    cagnotte.Participants.Any(p =>
                        p.UtilisateurId == invite.UtilisateurId &&
                        !p.EstExclu);

                if (dejaMembre)
                    return (false, "Cet utilisateur est déjà membre de la cagnotte.", null);
            }

            // Générer un token sécurisé
            string token = Convert.ToHexString(
                RandomNumberGenerator.GetBytes(32));

            var invitation = new Invitation
            {
                Token = token,
                CagnotteId = model.CagnotteId,
                ParrainId = parrainId,
                EmailInvite = emailInvite,
                EstUtilise = false,
                DateCreation = DateTime.UtcNow,
                DateExpiration = DateTime.UtcNow.AddDays(7)
            };

            await _parrainageRepository.AddInvitationAsync(invitation);
            await _parrainageRepository.SaveChangesAsync();

            // Construire le lien de confirmation
            string lien = $"{baseUrl.TrimEnd('/')}/Parrainage/AccepterInvitation?token={Uri.EscapeDataString(token)}";

            if (!envoyerEmail)
{
    return (
        true,
        "Lien d'invitation généré avec succès.",
        lien
    );
}

string sujet = "Invitation à rejoindre une cagnotte";

string corps = $@"
    <h2>Vous êtes invité(e) à rejoindre une cagnotte !</h2>
    <p>{parrain.Prenom} {parrain.Nom} vous invite à rejoindre sa cagnotte.</p>
    <p>Pour accepter l'invitation, cliquez sur le lien suivant :</p>
    <a href='{lien}'>Accepter l'invitation</a>
    <p>Ce lien expire dans 7 jours.</p>";

try
{
    await _emailService.SendInvitationEmail(
        emailInvite,
        sujet,
        corps);

    return (true, "Invitation envoyée avec succès.", lien);
}
catch (Exception)
{
    return (
        false,
        "L'invitation a été créée, mais l'envoi de l'e-mail a échoué.",
        lien
    );
}
        }

        // 2. Vérifier une invitation
        public async Task<(bool Success, string Message, Invitation? Invitation)>
            VerifierInvitationAsync(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
                return (false, "Token invalide.", null);

            var invitation = await _parrainageRepository
                .GetInvitationByTokenAsync(token);

            if (invitation == null)
                return (false, "Invitation introuvable.", null);

            if (invitation.EstUtilise)
                return (false, "Cette invitation a déjà été utilisée.", null);

            if (invitation.DateExpiration <= DateTime.UtcNow)
                return (false, "Cette invitation a expiré.", null);

            return (true, "Invitation valide.", invitation);
        }

       
// 3. Confirmer une invitation
public async Task<(bool Success, string Message)>
    ConfirmerInvitationAsync(string token, int inviteId)
{
    var verification = await VerifierInvitationAsync(token);

    if (!verification.Success || verification.Invitation == null)
        return (false, verification.Message);

    var invitation = verification.Invitation;

    // Récupérer le compte connecté
    var invite = await _utilisateurRepository.GetByIdAsync(inviteId);

    if (invite == null)
        return (false, "Compte utilisateur introuvable.");

    // Vérifier l'adresse uniquement si l'invitation
    // a été créée avec une adresse e-mail.
    if (!string.IsNullOrWhiteSpace(invitation.EmailInvite))
    {
        if (!string.Equals(
            invite.Email.Trim(),
            invitation.EmailInvite.Trim(),
            StringComparison.OrdinalIgnoreCase))
        {
            return (
                false,
                "Cette invitation est destinée à une autre adresse e-mail."
            );
        }
    }

    // Empêcher le parrain d'accepter sa propre invitation
    if (invitation.ParrainId == inviteId)
        return (false, "Vous ne pouvez pas accepter votre propre invitation.");

    // Ajouter le filleul comme participant
    var resultatAjout = await _cagnotteService.AjouterFilleulAsync(
        invitation.CagnotteId,
        invitation.ParrainId,
        inviteId);

    if (!resultatAjout.Success)
        return resultatAjout;

    // Enregistrer le parrainage
    var parrainage = new Parrainage
    {
        ParrainId = invitation.ParrainId,
        InviteId = inviteId,
        CagnotteId = invitation.CagnotteId,
        DateParrainage = DateTime.UtcNow
    };

    await _parrainageRepository.AddParrainageAsync(parrainage);

    invitation.EstUtilise = true;

    await _parrainageRepository.SaveChangesAsync();

    return (
        true,
        "Votre invitation a été acceptée. Vous avez rejoint la cagnotte !"
    );
}

        // 4. Consulter les parrainages d'une cagnotte
        public async Task<List<Parrainage>>
            GetParrainagesByCagnotteAsync(int cagnotteId)
        {
            return await _parrainageRepository
                .GetParrainagesByCagnotteAsync(cagnotteId);
        }
    
    public async Task<(bool Success, string Message, string? Lien)>
    GenererLienPublicAsync(
        int cagnotteId,
        int parrainId,
        string baseUrl)
{
    var cagnotte = await _cagnotteService.GetCagnotteByIdAsync(cagnotteId);

    if (cagnotte == null)
        return (false, "Cette cagnotte n'existe pas.", null);

    bool estProprietaire = cagnotte.ProprietaireId == parrainId;

    bool estParticipant = cagnotte.Participants.Any(p =>
        p.UtilisateurId == parrainId && !p.EstExclu);

    if (!estProprietaire && !estParticipant)
        return (false, "Vous n'êtes pas membre de cette cagnotte.", null);

    var invitation = new Invitation
    {
        Token = Convert.ToHexString(
            RandomNumberGenerator.GetBytes(32)),
        CagnotteId = cagnotteId,
        ParrainId = parrainId,
        EmailInvite = null,
        EstUtilise = false,
        DateCreation = DateTime.UtcNow,
        DateExpiration = DateTime.UtcNow.AddDays(7)
    };

    await _parrainageRepository.AddInvitationAsync(invitation);
    await _parrainageRepository.SaveChangesAsync();

    string lien = $"{baseUrl.TrimEnd('/')}/Parrainage/AccepterInvitation?token={invitation.Token}";

    return (
        true,
        "Votre lien de partage a été généré avec succès.",
        lien
    );
}


    }
}
