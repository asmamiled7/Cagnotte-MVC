
using Cagnotte.Models;
using Microsoft.EntityFrameworkCore;

namespace Cagnotte.Models.Data
{
    public class CagnotteDbContext : DbContext
    {
        public CagnotteDbContext(
            DbContextOptions<CagnotteDbContext> options)
            : base(options)
        {
        }

        public DbSet<Utilisateur> Utilisateurs { get; set; } = null!;
        public DbSet<Cagnotte> Cagnottes { get; set; } = null!;
        public DbSet<Participant> Participants { get; set; } = null!;
        public DbSet<Invitation> Invitations { get; set; } = null!;
        public DbSet<Virement> Virements { get; set; } = null!;
        public DbSet<Distribution> Distributions { get; set; } = null!;
        public DbSet<Parrainage> Parrainages { get; set; } = null!;
        public DbSet<DemandePrioritaire> DemandesPrioritaires { get; set; } = null!;
        public DbSet<Vote> Votes { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =========================================
            // 1. UTILISATEUR
            // =========================================

            modelBuilder.Entity<Utilisateur>(entity =>
            {
                entity.HasKey(u => u.UtilisateurId);

                entity.Property(u => u.Nom)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(u => u.Prenom)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(u => u.Email)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.HasIndex(u => u.Email)
                    .IsUnique();

                entity.Property(u => u.RIB)
                    .HasMaxLength(34);

                entity.Property(u => u.MotDePasseHash)
                    .IsRequired();
            });

            // =========================================
            // 2. CAGNOTTE
            // =========================================

            modelBuilder.Entity<Cagnotte>(entity =>
            {
                entity.HasKey(c => c.Id);

                entity.Property(c => c.Nom)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(c => c.MontantMensuel)
                    .HasPrecision(18, 2);

                entity.Property(c => c.MontantTotal)
                    .HasPrecision(18, 2);

                entity.Property(c => c.RIB)
                    .IsRequired()
                    .HasMaxLength(34);

                // Gestion des cycles
                entity.Property(c => c.NumeroCycleEnCours)
                    .HasDefaultValue(1);

                // État de clôture
                entity.Property(c => c.EstTerminee)
                    .HasDefaultValue(false);

                // Relation avec le propriétaire
                entity.HasOne(c => c.Proprietaire)
                    .WithMany()
                    .HasForeignKey(c => c.ProprietaireId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Relation avec les participants
                entity.HasMany(c => c.Participants)
                    .WithOne(p => p.Cagnotte)
                    .HasForeignKey(p => p.CagnotteId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // =========================================
            // 3. PARTICIPANT
            // =========================================

            modelBuilder.Entity<Participant>(entity =>
            {
                entity.HasKey(p => p.ParticipantId);

                entity.HasOne(p => p.Utilisateur)
                    .WithMany()
                    .HasForeignKey(p => p.UtilisateurId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Un utilisateur ne peut être ajouté
                // qu'une seule fois à une cagnotte.
                entity.HasIndex(p => new
                {
                    p.CagnotteId,
                    p.UtilisateurId
                }).IsUnique();
            });

            // =========================================
            // 4. INVITATION
            // =========================================

            modelBuilder.Entity<Invitation>(entity =>
            {
                entity.HasKey(i => i.Id);

                entity.Property(i => i.Token)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.HasIndex(i => i.Token)
                    .IsUnique();

                entity.Property(i => i.EmailInvite)
                    .IsRequired(false)
                    .HasMaxLength(150);

                entity.HasOne(i => i.Cagnotte)
                    .WithMany()
                    .HasForeignKey(i => i.CagnotteId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(i => i.Parrain)
                    .WithMany()
                    .HasForeignKey(i => i.ParrainId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // =========================================
            // 5. PARRAINAGE
            // =========================================

            modelBuilder.Entity<Parrainage>(entity =>
            {
                entity.HasKey(p => p.Id);

                entity.HasOne(p => p.Parrain)
                    .WithMany()
                    .HasForeignKey(p => p.ParrainId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(p => p.Invite)
                    .WithMany()
                    .HasForeignKey(p => p.InviteId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(p => p.Cagnotte)
                    .WithMany()
                    .HasForeignKey(p => p.CagnotteId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Un filleul ne peut être parrainé
                // qu'une seule fois dans une cagnotte.
                entity.HasIndex(p => new
                {
                    p.CagnotteId,
                    p.InviteId
                }).IsUnique();
            });

            // =========================================
            // 6. VIREMENT
            // =========================================

            modelBuilder.Entity<Virement>(entity =>
            {
                entity.HasKey(v => v.Id);

                entity.Property(v => v.Montant)
                    .HasPrecision(18, 2);

                entity.Property(v => v.RIBEmetteur)
                    .IsRequired()
                    .HasMaxLength(34);

                entity.Property(v => v.RIBDestinataire)
                    .IsRequired()
                    .HasMaxLength(34);

                entity.Property(v => v.Statut)
                    .IsRequired()
                    .HasMaxLength(30);

                entity.Property(v => v.TypeVirement)
                    .IsRequired()
                    .HasMaxLength(30);

                // Numéro du cycle concerné
                entity.Property(v => v.NumeroCycle)
                    .HasDefaultValue(1);

                entity.HasOne(v => v.Utilisateur)
                    .WithMany()
                    .HasForeignKey(v => v.UtilisateurId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(v => v.Cagnotte)
                    .WithMany()
                    .HasForeignKey(v => v.CagnotteId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Un seul paiement par utilisateur,
                // pour une cagnotte et un cycle.
                entity.HasIndex(v => new
                {
                    v.CagnotteId,
                    v.UtilisateurId,
                    v.NumeroCycle
                }).IsUnique();
            });

            // =========================================
            // 7. DISTRIBUTION
            // =========================================

            modelBuilder.Entity<Distribution>(entity =>
            {
                entity.HasKey(d => d.Id);

                entity.Property(d => d.Montant)
                    .HasPrecision(18, 2);

                // Numéro du cycle concerné
                entity.Property(d => d.NumeroCycle)
                    .HasDefaultValue(1);

                entity.HasOne(d => d.Cagnotte)
                    .WithMany()
                    .HasForeignKey(d => d.CagnotteId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.Beneficiaire)
                    .WithMany()
                    .HasForeignKey(d => d.BeneficiaireId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Une seule distribution par cycle.
                entity.HasIndex(d => new
                {
                    d.CagnotteId,
                    d.NumeroCycle
                }).IsUnique();

                // Un bénéficiaire ne peut recevoir
                // qu'un seul tour dans cette cagnotte.
                entity.HasIndex(d => new
                {
                    d.CagnotteId,
                    d.BeneficiaireId
                }).IsUnique();
            });

            // =========================================
            // 8. DEMANDE PRIORITAIRE
            // =========================================

            modelBuilder.Entity<DemandePrioritaire>(entity =>
            {
                entity.ToTable("DemandePrioritaire");

                entity.HasKey(d => d.Id);

                entity.Property(d => d.Description)
                    .IsRequired();

                entity.HasOne<Utilisateur>()
                    .WithMany()
                    .HasForeignKey(d => d.UtilisateurId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne<Cagnotte>()
                    .WithMany()
                    .HasForeignKey(d => d.CagnotteId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // =========================================
            // 9. VOTE
            // =========================================

            modelBuilder.Entity<Vote>(entity =>
            {
                entity.ToTable("Vote");

                entity.HasKey(v => v.Id);

                entity.HasOne(v => v.Demande)
                    .WithMany(d => d.Votes)
                    .HasForeignKey(v => v.DemandeId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Un utilisateur ne peut voter
                // qu'une seule fois pour une demande.
                entity.HasIndex(v => new
                {
                    v.DemandeId,
                    v.UtilisateurId
                }).IsUnique();
            });
        }
    }
}
