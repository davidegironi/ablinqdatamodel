using AB.LinqData.Model;
#if NETFRAMEWORK
using AB.LinqDataModelSample.Model.Entity;
#else
using AB.LinqDataModelSample.Model.Entity.Models;
#endif

namespace AB.LinqDataModelSample.Model.Repositories
{
    public class BlogsRepository : GenericLinqDataRepository<blogs, ABLinqDataModelSampleModel>
    {
        public BlogsRepository() : base() { }
    }
}
