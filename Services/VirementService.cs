
using Cagnotte.Models;
using Cagnotte.Models.Data;
using Cagnotte.Repositories.Interfaces;
using Cagnotte.Services.Interfaces;
using Cagnotte.ViewModels.Virement;
using Microsoft.EntityFrameworkCore;

namespace Cagnotte.Services
{
    public class VirementService : IVirementService
    {
        private readonly IVirementRepository _virementRepository;
        private readonly CagnotteDbContext _context;

        public VirementService(
            IVirementRepository virementRepository,
            CagnotteDbContext context)
        {
            _virementRepository = virementRepository;
            _context = context;
        }

        public async Task<ConfirmerVirementViewModel> PreparerVirementAsync(
            int cagnotteId,
            int utilisateurId)
        {
            var cagnotte = await _context.Cagnottes
                .Include(c => c.Participants)
                .FirstOrDefaultAsync(c => c.Id == cagnotteId);

            if (cagnotte == null)
                throw new InvalidOperationException("Cagnotte introuvable.");

            VerifierMembreActif(cagnotte, utilisateurId);

            if (cagnotte.EstTerminee)
                throw new InvalidOperationException("Cette cagnotte est terminée.");

            var utilisateur = await _context.Utilisateurs
                .FirstOrDefaultAsync(u => u.UtilisateurId == utilisateurId);

            if (utilisateur == null)
                throw new InvalidOperationException("Utilisateur introuvable.");

            if (string.IsNullOrWhiteSpace(utilisateur.RIB))
                throw new InvalidOperationException(
                    "Veuillez renseigner votre RIB dans votre profil avant de payer.");

            if (string.IsNullOrWhiteSpace(cagnotte.RIB))
                throw new InvalidOperationException(
                    "Le RIB destinataire de la cagnotte est manquant.");

            int cycle = cagnotte.NumeroCycleEnCours;

            var paiementExistant =
                await _virementRepository.GetByUtilisateurEtCycleAsync(
                    cagnotteId, utilisateurId, cycle);

            if (paiementExistant != null)
                throw new InvalidOperationException(
                    "Vous avez déjà payé pour ce cycle.");

            return new ConfirmerVirementViewModel
            {
                CagnotteId = cagnotte.Id,
                Montant = cagnotte.MontantMensuel,
                NumeroCycle = cycle,
                RIBEmetteur = utilisateur.RIB,
                RIBDestinataire = cagnotte.RIB,
                ConfirmePaiement = false
            };
        }

        public async Task<Virement> ConfirmerVirementAsync(
            ConfirmerVirementViewModel model,
            int utilisateurId)
        {
            if (!model.ConfirmePaiement)
                throw new InvalidOperationException(
                    "Vous devez confirmer le paiement.");

            var cagnotte = await _context.Cagnottes
                .Include(c => c.Participants)
                .FirstOrDefaultAsync(c => c.Id == model.CagnotteId);

            if (cagnotte == null)
                throw new InvalidOperationException("Cagnotte introuvable.");

            VerifierMembreActif(cagnotte, utilisateurId);

            if (cagnotte.EstTerminee)
                throw new InvalidOperationException("Cette cagnotte est terminée.");

            var utilisateur = await _context.Utilisateurs
                .FirstOrDefaultAsync(u => u.UtilisateurId == utilisateurId);

            if (utilisateur == null)
                throw new InvalidOperationException("Utilisateur introuvable.");

            if (string.IsNullOrWhiteSpace(utilisateur.RIB) ||
                string.IsNullOrWhiteSpace(cagnotte.RIB))
                throw new InvalidOperationException(
                    "Le RIB de l'émetteur ou du destinataire est manquant.");

            int cycle = cagnotte.NumeroCycleEnCours;

            var paiementExistant =
                await _virementRepository.GetByUtilisateurEtCycleAsync(
                    cagnotte.Id, utilisateurId, cycle);

            if (paiementExistant != null)
                throw new InvalidOperationException(
                    "Vous avez déjà payé pour ce cycle.");

            var virement = new Virement
            {
                UtilisateurId = utilisateurId,
                CagnotteId = cagnotte.Id,
                NumeroCycle = cycle,
                Montant = cagnotte.MontantMensuel,
                RIBEmetteur = utilisateur.RIB,
                RIBDestinataire = cagnotte.RIB,
                Statut = "Réussi",
                TypeVirement = "Simulation",
                PeriodeConcernee = DateTime.UtcNow,
                DateVirement = DateTime.UtcNow
            };

            await _virementRepository.AjouterAsync(virement);
            await _virementRepository.SaveChangesAsync();

            return virement;
        }

        public async Task<List<Virement>> GetVirementsDuCycleAsync(
            int cagnotteId,
            int numeroCycle)
        {
            return await _virementRepository
                .GetByCagnotteEtCycleAsync(cagnotteId, numeroCycle);
        }

        public async Task<List<Virement>> GetHistoriqueAsync(
            int cagnotteId)
        {
            return await _virementRepository
                .GetHistoriqueByCagnotteAsync(cagnotteId);
        }

        private static void VerifierMembreActif(
    Cagnotte.Models.Cagnotte cagnotte,
    int utilisateurId)
{
    bool estProprietaire =
        cagnotte.ProprietaireId == utilisateurId;

    bool estParticipantActif = cagnotte.Participants.Any(p =>
        p.UtilisateurId == utilisateurId && !p.EstExclu);

    if (!estProprietaire && !estParticipantActif)
        throw new InvalidOperationException(
            "Vous ne faites pas partie de cette cagnotte.");
}
    }
}
