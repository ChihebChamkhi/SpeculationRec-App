using System;
using Microsoft.EntityFrameworkCore;
using SystemRec.Core.Domain.Entities;

namespace SystemRec.Infrastructure.Persistence.Context
{
    public class SystemRecDbContext : DbContext
    {

        public SystemRecDbContext(DbContextOptions<SystemRecDbContext> options)
          : base(options)
        {
        }



        // DbSets
        public DbSet<Utilisateur> Utilisateurs { get; set; }
        public DbSet<Usine> Usines { get; set; }
        public DbSet<Speculation> Speculations { get; set; }
        public DbSet<Article> Articles { get; set; }
        public DbSet<Centre> Centres { get; set; }
        public DbSet<CentreSpeculation> CentreSpeculations { get; set; }
        public DbSet<Messagerie> Messageries { get; set; }
        public DbSet<TypeReclamation> TypeReclamations { get; set; }
        public DbSet<SousType> SousTypes { get; set; }
        public DbSet<RecSousType> RecSousTypes { get; set; }
        public DbSet<FicheReclamation> FicheReclamations { get; set; }
        public DbSet<PieceJoint> PiecesJointes { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Data Source=(localdb)\mssqllocaldb;
                                       Initial Catalog=SystemRecDB;
                                       Integrated Security=true;
                                       MultipleActiveResultSets=true");
            optionsBuilder.UseLazyLoadingProxies();
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                var idProperty = entityType.FindProperty("Id");
                if (idProperty != null && idProperty.ClrType == typeof(Guid))
                {
                    modelBuilder.Entity(entityType.ClrType)
                        .Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasDefaultValueSql("NEWID()");
                }
            }

            modelBuilder.Entity<Usine>()
                .HasOne(u => u.Utilisateur)
                .WithMany(user => user.Usines)
                .HasForeignKey(u => u.FKUtilisateur)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Speculation>()
                .HasOne(s => s.Utilisateur)
                .WithMany(u => u.Speculations)
                .HasForeignKey(s => s.FKUtilisateur)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Messagerie>()
                .HasOne(m => m.Utilisateur)
                .WithMany(u => u.Messageries)
                .HasForeignKey(m => m.FKUtilisateur)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Article>()
                .HasOne(a => a.Speculation)
                .WithMany(s => s.Articles)
                .HasForeignKey(a => a.FKSpeculation)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CentreSpeculation>()
                .HasOne(cs => cs.Centre)
                .WithMany(c => c.CentresSpeculation)
                .HasForeignKey(cs => cs.FKCentre)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CentreSpeculation>()
                .HasOne(cs => cs.Speculation)
                .WithMany(s => s.CentresSpeculation)
                .HasForeignKey(cs => cs.FKSpeculation)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RecSousType>()
                .HasOne(rs => rs.SousType)
                .WithMany(st => st.RecSousTypes)
                .HasForeignKey(rs => rs.FKSousType)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RecSousType>()
                .HasOne(rs => rs.TypeReclamation)
                .WithMany(tr => tr.RecSousTypes)
                .HasForeignKey(rs => rs.FKTypeReclamation)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Messagerie>()
                .HasOne(m => m.Speculation)
                .WithMany(s => s.Messageries)
                .HasForeignKey(m => m.FKSpeculation)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<FicheReclamation>()
                .HasOne(fr => fr.CentreSpeculation)
                .WithMany(cs => cs.FichesReclamation)
                .HasForeignKey(fr => fr.FKCentreSpeculation)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<FicheReclamation>()
                .HasOne(fr => fr.Usine)
                .WithMany(u => u.FichesReclamation)
                .HasForeignKey(fr => fr.FKUsine)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<FicheReclamation>()
                .HasOne(fr => fr.RecSousType)
                .WithMany(rs => rs.FichesReclamation)
                .HasForeignKey(fr => fr.FKRec_soustype)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PieceJoint>()
                .HasOne(pj => pj.FicheReclamation)
                .WithMany(fr => fr.PiecesJointes)
                .HasForeignKey(pj => pj.FKFicheReclamation)
                .OnDelete(DeleteBehavior.Cascade);

            base.OnModelCreating(modelBuilder);
        }
    }
}