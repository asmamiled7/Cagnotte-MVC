using Cagnotte.Services.Interfaces;

namespace Cagnotte.Services
{
    public class DateLimiteService : IDateLimiteService
    {
        private readonly ILogger<DateLimiteService> _logger;

        public DateLimiteService(ILogger<DateLimiteService> logger)
        {
            _logger = logger;
        }

        public DateTime CalculerDateLimite(
            DateTime dateCreation,
            int moisDemande,
            int anneeDemande,
            DateTime? premiereDateLimite = null)
        {
            _logger.LogInformation(
                "Calcul de la date limite pour {Mois}/{Annee}",
                moisDemande,
                anneeDemande);

            if (moisDemande < 1 || moisDemande > 12)
                throw new ArgumentOutOfRangeException(nameof(moisDemande));

            if (anneeDemande < 1 || anneeDemande > 9999)
                throw new ArgumentOutOfRangeException(nameof(anneeDemande));

            int moisCreation = dateCreation.Month;
            int anneeCreation = dateCreation.Year;

            // Cas du premier mois
            if (moisDemande == moisCreation && anneeDemande == anneeCreation)
            {
                DateTime dateLimitee =
                    premiereDateLimite ?? dateCreation.AddDays(6);

                _logger.LogInformation(
                    "Date limite du premier mois : {DateLimite}",
                    dateLimitee);

                return dateLimitee;
            }

            // Pour les mois suivants : le 10 du mois
            DateTime dateLimite = new DateTime(
                anneeDemande,
                moisDemande,
                Math.Min(10, DateTime.DaysInMonth(anneeDemande, moisDemande)));

            // Calcul du mois précédent
            int moisPrecedent = moisDemande - 1;
            int anneePrecedente = anneeDemande;

            if (moisPrecedent < 1)
            {
                moisPrecedent = 12;
                anneePrecedente--;
            }

            DateTime dateLimitePrecedenteSimulee;

            if (moisPrecedent == moisCreation &&
                anneePrecedente == anneeCreation)
            {
                dateLimitePrecedenteSimulee =
                    premiereDateLimite ?? dateCreation.AddDays(6);
            }
            else
            {
                dateLimitePrecedenteSimulee = new DateTime(
                    anneePrecedente,
                    moisPrecedent,
                    Math.Min(10, DateTime.DaysInMonth(
                        anneePrecedente,
                        moisPrecedent)));
            }

            if (dateLimite.Year == dateLimitePrecedenteSimulee.Year &&
                dateLimite.Month == dateLimitePrecedenteSimulee.Month)
            {
                dateLimite = dateLimite.AddMonths(1);
            }

            if (dateLimite <= dateCreation)
            {
                dateLimite = dateLimite.AddMonths(1);
            }

            _logger.LogInformation(
                "Date limite calculée : {DateLimite}",
                dateLimite);

            return dateLimite;
        }
    }
}