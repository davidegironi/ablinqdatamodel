using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using AB.LinqDataModelSample.Model.Entity.Models;

#nullable disable

namespace AB.LinqDataModelSample.Model.Entity.Context
{
    public partial class tst_ablinqdatamodeltestContext : DbContext
    {
        public tst_ablinqdatamodeltestContext()
        {
        }

        public tst_ablinqdatamodeltestContext(DbContextOptions<tst_ablinqdatamodeltestContext> options)
            : base(options)
        {
        }

        public virtual DbSet<blogs> blogs { get; set; }
        public virtual DbSet<posts> posts { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(System.Configuration.ConfigurationManager.AppSettings["tst_ablinqdatamodeltestConnectionString"]);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<blogs>(entity =>
            {
                entity.HasKey(e => e.blogs_id);

                entity.HasIndex(e => e.blogs_title)
                #if NETFRAMEWORK
                    .HasName("IX_blogs_title")
                #else
                    .HasDatabaseName("IX_blogs_title")
                #endif
                    
                    .IsUnique();

                entity.Property(e => e.blogs_description)
                    .IsRequired()
                    .HasColumnType("text");

                entity.Property(e => e.blogs_title)
                    .IsRequired()
                    .HasMaxLength(256)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<posts>(entity =>
            {
                entity.HasKey(e => e.posts_id);

                entity.HasIndex(e => e.posts_id)
                #if NETFRAMEWORK
                    .HasName("IX_posts_title")
                #else
                    .HasDatabaseName("IX_posts_title")
                #endif
                    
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
