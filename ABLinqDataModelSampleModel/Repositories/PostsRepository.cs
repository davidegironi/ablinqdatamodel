using AB.LinqData.Model;
using System.Linq;
using System.Text.RegularExpressions;
#if NETFRAMEWORK
using AB.LinqDataModelSample.Model.Entity;
#else
using AB.LinqDataModelSample.Model.Entity.Models;
#endif

namespace AB.LinqDataModelSample.Model.Repositories
{
    public class PostsRepository : GenericLinqDataRepository<posts, ABLinqDataModelSampleModel>
    {
        public PostsRepository() : base() { }

        public override bool CanAdd(ref string[] errors, posts item)
        {
            errors = new string[] { };

            bool ret = base.CanAdd(ref errors, item);
            if (!ret)
                return ret;

            //to not check external blogs_id key to throw exception
            try
            {
                if (!Regex.Match(item.posts_title, @"^[a-zA-Z0-9_\.'-]*$", RegexOptions.IgnoreCase).Success
                    ||
                    (item.posts_title.Length < 1 || item.posts_title.Length > 128)
                )
                {
                    ret = false;
                    errors = errors.Concat(new string[] { "Post title may contain letters (a-z, A-Z), numbers (0-9), dashes (-), underscores (_) and periods (.). It should be 1 to 128 lenght." }).ToArray();
                }
            }
            catch
            {
                ret = false;
                errors = errors.Concat(new string[] { "Post title could not be empty." }).ToArray();
            }

            if (ret)
            {
                if (Any(r => r.posts_title == item.posts_title))
                {
                    ret = false;
                    errors = errors.Concat(new string[] { "Post already inserted." }).ToArray();
                }
            }

            return ret;
        }
    }

}
