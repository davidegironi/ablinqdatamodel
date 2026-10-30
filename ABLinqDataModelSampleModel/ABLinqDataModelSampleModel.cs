using AB.LinqData.Model;
using AB.LinqDataModelSample.Model.Repositories;
using System;
#if NETFRAMEWORK
using AB.LinqDataModelSample.Model.Entity;
#else
using AB.LinqDataModelSample.Model.Entity.Context;
#endif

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
        public ABLinqDataModelSampleModel()
        {
            Type contextType = typeof(tst_ablinqdatamodeltestContext);
            object[] contextParameters = new object[] { };

            Initialize(contextType, contextParameters);
        }
    }
}
