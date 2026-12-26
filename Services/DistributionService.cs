
using Cagnotte.Models;
using Cagnotte.Models.Data;
using Cagnotte.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Cagnotte.Services
{
    public class DistributionService : IDistributionService
    {
        private readonly CagnotteDbContext _context;
        private readonly ILogger<DistributionService> _logger;

        public DistributionService(
            CagnotteDbContext context,
            ILogger<DistributionService> logger)
        {
            _context = context;
            _logger = logger;
        }

        // Vérifier les paiements de tous les membres
        public async Task<bool> TousLesMembresOntPayeAsync(
            int cagnotteId,
            int numeroCycle)
        {
            var cagnotte = await _context.Cagnottes
                .Include(c => c.Participants)
                .FirstOrDefaultAsync(c => c.Id == cagnotteId);

            if (cagnotte == null)
                throw new InvalidOperationException("Cagnotte introuvable.");

            var membresActifs = cagnotte.Participants
                .Where(p => !p.EstExclu)
                .Select(p => p.UtilisateurId)
                .Append(cagnotte.ProprietaireId)
                .Distinct()
                .ToList();

            var utilisateursPayes = await _context.Virements
                .Where(v =>
                    v.CagnotteId == cagnotteId &&
                    v.NumeroCycle == numeroCycle &&
                    v.Statut == "Réussi")
                .Select(v => v.UtilisateurId)
                .Distinct()
                .ToListAsync();

            return membresActifs.All(id => utilisateursPayes.Contains(id));
        }

        // Exécuter une distribution
        public async Task<Distribution> ExecuterDistributionAsync(
            int cagnotteId,
            int proprietaireId)
        {
            using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                // 1. Récupérer la cagnotte
                var cagnotte = await _context.Cagnottes
                    .Include(c => c.Participants)
                    .FirstOrDefaultAsync(c => c.Id == cagnotteId);

                if (cagnotte == null)
                    throw new InvalidOperationException(
                        "Cagnotte introuvable.");

                // 2. Vérifier le propriétaire
                if (cagnotte.ProprietaireId != proprietaireId)
                    throw new UnauthorizedAccessException(
                        "Seul le propriétaire peut lancer la distribution.");

                // 3. Vérifier si la cagnotte est terminée
                if (cagnotte.EstTerminee)
                    throw new InvalidOperationException(
                        "Cette cagnotte est déjà terminée.");

                int cycle = cagnotte.NumeroCycleEnCours;

                // 4. Vérifier qu'aucune distribution n'existe pour ce cycle
                bool dejaDistribue = await _context.Distributions
                    .AnyAsync(d =>
                        d.CagnotteId == cagnotteId &&
                        d.NumeroCycle == cycle);

                if (dejaDistribue)
                    throw new InvalidOperationException(
                        "La distribution de ce cycle a déjà été effectuée.");

                // 5. Récupérer les membres actifs + propriétaire
                var membresActifs = cagnotte.Participants
                    .Where(p => !p.EstExclu)
                    .Select(p => p.UtilisateurId)
                    .Append(cagnotte.ProprietaireId)
                    .Distinct()
                    .ToList();

                // 6. Vérifier tous les paiements du cycle
                var utilisateursPayes = await _context.Virements
                    .Where(v =>
                        v.CagnotteId == cagnotteId &&
                        v.NumeroCycle == cycle &&
                        v.Statut == "Réussi")
                    .Select(v => v.UtilisateurId)
                    .Distinct()
                    .ToListAsync();

                var membresEnRetard = membresActifs
                    .Where(id => !utilisateursPayes.Contains(id))
                    .ToList();

                if (membresEnRetard.Any())
                {
                    throw new InvalidOperationException(
                        $"Distribution impossible : {membresEnRetard.Count} membre(s) n'ont pas encore payé.");
                }

                // 7. Récupérer les membres ayant déjà reçu leur tour
                var beneficiairesPrecedents =
                    await _context.Distributions
                        .Where(d => d.CagnotteId == cagnotteId)
                        .Select(d => d.BeneficiaireId)
                        .Distinct()
                        .ToListAsync();

                // 8. Membres qui n'ont pas encore reçu leur tour
                var beneficiairesEligibles = membresActifs
                    .Where(id => !beneficiairesPrecedents.Contains(id))
                    .ToList();

                if (!beneficiairesEligibles.Any())
                    throw new InvalidOperationException(
                        "Tous les membres ont déjà reçu leur tour.");

                // 9. Chercher une demande prioritaire acceptée
                int? beneficiaireId = null;
                bool parPriorite = false;

                var demandes = await _context.DemandesPrioritaires
                    .Include(d => d.Votes)
                    .Where(d => d.CagnotteId == cagnotteId)
                    .OrderBy(d => d.DateSoumission)
                    .ToListAsync();

                foreach (var demande in demandes)
                {
                    // Le bénéficiaire demandé doit être éligible
                    if (!beneficiairesEligibles.Contains(
                        demande.UtilisateurId))
                        continue;

                    // Compter uniquement les votes des membres actifs
                    var votesValides = demande.Votes
                        .Where(v => membresActifs.Contains(v.UtilisateurId))
                        .ToList();

                    int votesFavorables = votesValides
                        .Count(v => v.EstAccepte);

                    double pourcentage = membresActifs.Count == 0
                        ? 0
                        : (double)votesFavorables /
                          membresActifs.Count * 100;

                    if (pourcentage >= 70)
                    {
                        beneficiaireId = demande.UtilisateurId;
                        parPriorite = true;
                        demande.EstApprouvee = true;

                        _logger.LogInformation(
                            "Demande prioritaire {DemandeId} acceptée avec {Pourcentage}%",
                            demande.Id,
                            pourcentage);

                        break;
                    }
                }

                // 10. Si aucune priorité acceptée : tirage aléatoire
                if (beneficiaireId == null)
                {
                    int index = Random.Shared.Next(
                        beneficiairesEligibles.Count);

                    beneficiaireId = beneficiairesEligibles[index];

                    parPriorite = false;
                }

                // 11. Calculer le montant total
                decimal montantTotal =
                    cagnotte.MontantMensuel * membresActifs.Count;

                // 12. Créer la distribution
                var distribution = new Distribution
                {
                    CagnotteId = cagnotteId,
                    BeneficiaireId = beneficiaireId.Value,
                    Montant = montantTotal,
                    DateDistribution = DateTime.UtcNow,
                    PeriodeConcernee = DateTime.UtcNow,
                    NumeroCycle = cycle,
                    ParPriorite = parPriorite
                };

                await _context.Distributions.AddAsync(distribution);

                // 13. Vérifier si tous les membres ont reçu leur tour
                bool derniereDistribution =
                    beneficiairesPrecedents.Count + 1 >= membresActifs.Count;

                if (derniereDistribution)
                {
                    cagnotte.EstTerminee = true;
                    cagnotte.DateCloture = DateTime.UtcNow;
                }
                else
                {
                    cagnotte.NumeroCycleEnCours++;
                }

                // 14. Enregistrer et valider la transaction
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                _logger.LogInformation(
                    "Distribution du cycle {Cycle} effectuée pour la cagnotte {CagnotteId}. Bénéficiaire : {BeneficiaireId}",
                    cycle,
                    cagnotteId,
                    beneficiaireId);

                return distribution;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                _logger.LogError(
                    ex,
                    "Erreur lors de la distribution de la cagnotte {CagnotteId}",
                    cagnotteId);

                throw;
            }
        }

        // Historique des distributions
        public async Task<List<Distribution>> GetHistoriqueAsync(
            int cagnotteId)
        {
            return await _context.Distributions
                .Include(d => d.Beneficiaire)
                .Where(d => d.CagnotteId == cagnotteId)
                .OrderByDescending(d => d.NumeroCycle)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
