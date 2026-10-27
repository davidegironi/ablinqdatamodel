using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

#nullable disable

namespace AB.LinqDataModelSample.Model.Entity
{
    public partial class tst_ablinqdatamodeltestEntitiesContext : DbContext
    {
        private readonly string _connectionString;

        public tst_ablinqdatamodeltestEntitiesContext()
        {
        }

        public tst_ablinqdatamodeltestEntitiesContext(string connectionString)
        {
            _connectionString = connectionString;
        }

        public tst_ablinqdatamodeltestEntitiesContext(DbContextOptions<tst_ablinqdatamodeltestEntitiesContext> options)
            : base(options)
        {
        }

        public virtual DbSet<blog> blogs { get; set; }
        public virtual DbSet<post> posts { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)        {            if (!optionsBuilder.IsConfigured)            {                optionsBuilder.UseSqlServer(_connectionString ?? System.Configuration.ConfigurationManager.AppSettings["tst_ablinqdatamodeltestEntitiesConnectionString"]);            }        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<blog>(entity =>
            {
                entity.HasKey(e => e.blogs_id);

                entity.HasIndex(e => e.blogs_title, "IX_blogs_title")
                    .IsUnique();

                entity.Property(e => e.blogs_description)
                    .IsRequired()
                    .HasColumnType("text");

                entity.Property(e => e.blogs_title)
                    .IsRequired()
                    .HasMaxLength(256)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<post>(entity =>
            {
                entity.HasKey(e => e.posts_id);

                entity.HasIndex(e => e.posts_id, "IX_posts_title")
                    .IsUnique();

                entity.Property(e => e.posts_email)
                    .IsRequired()
                    .HasMaxLength(128)
                    .IsUnicode(false);

                entity.Property(e => e.posts_text)
                    .IsRequired()
                    .HasColumnType("text");

                entity.Property(e => e.posts_title)
                    .IsRequired()
                    .HasMaxLength(256)
                    .IsUnicode(false);

                entity.Property(e => e.posts_username)
                    .IsRequired()
                    .HasMaxLength(64)
                    .IsUnicode(false);

                entity.HasOne(d => d.blogs)
                    .WithMany(p => p.posts)
                    .HasForeignKey(d => d.blogs_id)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_posts_blogs");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
