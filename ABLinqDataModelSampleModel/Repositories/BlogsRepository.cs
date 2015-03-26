using AB.LinqData.Model;
using AB.LinqDataModelSample.Model.Entity;

namespace AB.LinqDataModelSample.Model.Repositories
{
    public class BlogsRepository : GenericLinqDataRepository<blog, ABLinqDataModelSampleModel>
    {
        public BlogsRepository() : base() { }
    }
}
