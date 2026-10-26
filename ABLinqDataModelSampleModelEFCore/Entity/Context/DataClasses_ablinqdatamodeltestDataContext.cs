using Microsoft.EntityFrameworkCore;

namespace AB.LinqDataModelSample.Model.Entity
{
    public class DataClasses_ablinqdatamodeltestDataContext : DbContext
    {
        private readonly string _connectionString;

        public DataClasses_ablinqdatamodeltestDataContext(string connectionString)
        {
            _connectionString = connectionString;
        }

        public DbSet<blog> blogs { get; set; }
        public DbSet<post> posts { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(_connectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<blog>(entity =>
            {
                entity.ToTable("blogs", "dbo");
                entity.HasKey(item => item.blogs_id);
                entity.Property(item => item.blogs_id).HasColumnName("blogs_id").ValueGeneratedOnAdd();
                entity.Property(item => item.blogs_title).HasColumnName("blogs_title").HasColumnType("varchar(256)").IsRequired();
                entity.Property(item => item.blogs_description).HasColumnName("blogs_description").HasColumnType("text").IsRequired();
                entity.HasMany(item => item.posts).WithOne(item => item.blog).HasForeignKey(item => item.blogs_id).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<post>(entity =>
            {
                entity.ToTable("posts", "dbo");
                entity.HasKey(item => item.posts_id);
                entity.Property(item => item.posts_id).HasColumnName("posts_id").ValueGeneratedOnAdd();
                entity.Property(item => item.blogs_id).HasColumnName("blogs_id").IsRequired();
                entity.Property(item => item.posts_title).HasColumnName("posts_title").HasColumnType("varchar(256)").IsRequired();
                entity.Property(item => item.posts_text).HasColumnName("posts_text").HasColumnType("text").IsRequired();
                entity.Property(item => item.posts_username).HasColumnName("posts_username").HasColumnType("varchar(64)").IsRequired();
                entity.Property(item => item.posts_email).HasColumnName("posts_email").HasColumnType("varchar(128)").IsRequired();
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
