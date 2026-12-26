namespace Cagnotte.Services.Interfaces
{
    public interface IDateLimiteService
    {
        DateTime CalculerDateLimite(
            DateTime dateCreation,
            int moisDemande,
            int anneeDemande,
            DateTime? premiereDateLimite = null);
    }
}