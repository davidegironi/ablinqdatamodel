using System.Collections.Generic;
using System.Data.Entity.Core.EntityClient;
using System.Data.Entity.Core.Objects;

namespace AB.LinqDataModelSample.Model.Entity
{
    public partial class tst_ablinqdatamodeltestEntitiesContext : ObjectContext
    {
        public tst_ablinqdatamodeltestEntitiesContext(string connectionString)
            : base(CreateEntityConnection(connectionString), "tst_ablinqdatamodeltestEntities")
        {
            ContextOptions.LazyLoadingEnabled = true;
        }

        public ObjectSet<blog> blogs => CreateObjectSet<blog>("blogs");

        public ObjectSet<post> posts => CreateObjectSet<post>("posts");

        public void SubmitChanges()
        {
            SaveChanges();
        }

        private static EntityConnection CreateEntityConnection(string connectionString)
        {
            var entityConnectionString = new EntityConnectionStringBuilder
            {
                Metadata = "res://*/Model_ablinqdatamodeltest.csdl|res://*/Model_ablinqdatamodeltest.ssdl|res://*/Model_ablinqdatamodeltest.msl",
                Provider = "System.Data.SqlClient",
                ProviderConnectionString = connectionString
            };

            return new EntityConnection(entityConnectionString.ConnectionString);
        }
    }

    public partial class blog
    {
        public blog()
        {
            posts = new HashSet<post>();
        }

        public int blogs_id { get; set; }

        public string blogs_title { get; set; }

        public string blogs_description { get; set; }

        public virtual ICollection<post> posts { get; set; }
    }

    public partial class post
    {
        public int posts_id { get; set; }

        public int blogs_id { get; set; }

        public string posts_title { get; set; }

        public string posts_text { get; set; }

        public string posts_username { get; set; }

        public string posts_email { get; set; }

        public virtual blog blog { get; set; }
    }

    public static class EntityModelLinqExtensions
    {
        public static void InsertOnSubmit<TEntity>(this ObjectSet<TEntity> entities, TEntity entity)
            where TEntity : class
        {
            entities.AddObject(entity);
        }

        public static void DeleteOnSubmit<TEntity>(this ObjectSet<TEntity> entities, TEntity entity)
            where TEntity : class
        {
            entities.DeleteObject(entity);
        }

        public static void DeleteAllOnSubmit<TEntity>(this ObjectSet<TEntity> entities, IEnumerable<TEntity> items)
            where TEntity : class
        {
            foreach (var item in items)
            {
                entities.DeleteObject(item);
            }
        }
    }
}
