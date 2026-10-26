using System.Data.Entity;

namespace AB.LinqDataModelSample.Model.Entity
{
    public class DataClasses_ablinqdatamodeltestDataContext : DbContext
    {
        public DataClasses_ablinqdatamodeltestDataContext(string connectionString)
            : base(connectionString)
        {
        }

        public DbSet<blog> blogs { get; set; }
        public DbSet<post> posts { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<blog>()
                .ToTable("blogs", "dbo")
                .HasKey(entity => entity.blogs_id);
            modelBuilder.Entity<blog>().Property(entity => entity.blogs_id)
                .HasColumnName("blogs_id")
                .HasDatabaseGeneratedOption(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.Identity);
            modelBuilder.Entity<blog>().Property(entity => entity.blogs_title)
                .HasColumnName("blogs_title")
                .HasColumnType("varchar")
                .HasMaxLength(256)
                .IsRequired();
            modelBuilder.Entity<blog>().Property(entity => entity.blogs_description)
                .HasColumnName("blogs_description")
                .HasColumnType("text")
                .IsRequired();

            modelBuilder.Entity<post>()
                .ToTable("posts", "dbo")
                .HasKey(entity => entity.posts_id);
            modelBuilder.Entity<post>().Property(entity => entity.posts_id)
                .HasColumnName("posts_id")
                .HasDatabaseGeneratedOption(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.Identity);
            modelBuilder.Entity<post>().Property(entity => entity.blogs_id)
                .HasColumnName("blogs_id")
                .IsRequired();
            modelBuilder.Entity<post>().Property(entity => entity.posts_title)
                .HasColumnName("posts_title")
                .HasColumnType("varchar")
                .HasMaxLength(256)
                .IsRequired();
            modelBuilder.Entity<post>().Property(entity => entity.posts_text)
                .HasColumnName("posts_text")
                .HasColumnType("text")
                .IsRequired();
            modelBuilder.Entity<post>().Property(entity => entity.posts_username)
                .HasColumnName("posts_username")
                .HasColumnType("varchar")
                .HasMaxLength(64)
                .IsRequired();
            modelBuilder.Entity<post>().Property(entity => entity.posts_email)
                .HasColumnName("posts_email")
                .HasColumnType("varchar")
                .HasMaxLength(128)
                .IsRequired();
            modelBuilder.Entity<blog>()
                .HasMany(entity => entity.posts)
                .WithRequired(entity => entity.blog)
                .HasForeignKey(entity => entity.blogs_id)
                .WillCascadeOnDelete(false);

            base.OnModelCreating(modelBuilder);
        }
    }
}
