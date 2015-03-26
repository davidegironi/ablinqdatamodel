using AB.LinqData.Model;
using System;
using System.Linq;
using AB.LinqDataModelSample.Model.Entity;
using AB.LinqDataModelSample.Model.Repositories;

namespace AB.LinqDataModelSample.Model
{
    public class ABLinqDataModelSampleModel : GenericLinqDataModel
    {
        // Repositories
        public BlogsRepository Blogs { get; protected set; }
        public PostsRepository Posts { get; protected set; }
        
        /// <summary>
        /// Initialize the model
        /// </summary>
        /// <param name="connectionString"></param>
        public ABLinqDataModelSampleModel(string connectionString)
        {
            Type contextType = typeof(DataClasses_ablinqdatamodeltestDataContext);
            object[] contextParameters = new object[] { connectionString };

            Initialize(contextType, contextParameters);
        }
    }
}
