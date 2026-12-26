
namespace Cagnotte.Models
{
    public class Vote
    {
        public int Id { get; set; }

        public int DemandeId { get; set; }

        public DemandePrioritaire Demande { get; set; } = null!;

        public int UtilisateurId { get; set; }

        public bool EstAccepte { get; set; }

        public DateTime DateVote { get; set; } = DateTime.UtcNow;
    }
}
