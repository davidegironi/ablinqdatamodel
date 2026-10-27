using AB.LinqDataModelSample.Model.Entity;
using NUnit.Framework;
using System.Configuration;
using System.Linq;

namespace AB.LinqDataModelSample.Model.Test
{
    [TestFixture]
    public class ABLinqDataModelTest
    {
        [SetUp]
        public void ClearData()
        {
            using (var context = new DataClasses_ablinqdatamodeltestDataContext(ConfigurationManager.AppSettings["ablinqdatamodeltestConnectionString"]))
            {
#if NETFRAMEWORK
                context.posts.DeleteAllOnSubmit(context.posts.ToList());
                context.blogs.DeleteAllOnSubmit(context.blogs.ToList());
                context.SubmitChanges();
#else
                context.posts.RemoveRange(context.posts.ToList());
                context.blogs.RemoveRange(context.blogs.ToList());
                context.SaveChanges();
#endif
            }
        }

        [Test]
        public void ModelInitializesSharedGenericRepositories()
        {
            var model = new AB.LinqDataModelSample.Model.ABLinqDataModelSampleModel(string.Empty);

            Assert.That(model.Blogs, Is.Not.Null);
            Assert.That(model.Posts, Is.Not.Null);
        }

        [Test]
        public void CanCreateReadUpdateAndDeleteBlogPost()
        {
            using (var context = new DataClasses_ablinqdatamodeltestDataContext(ConfigurationManager.AppSettings["ablinqdatamodeltestConnectionString"]))
            {
                var blog = new blog
                {
                    blogs_title = "Blog1",
                    blogs_description = "test description"
                };
#if NETFRAMEWORK
                context.blogs.InsertOnSubmit(blog);
                context.SubmitChanges();
#else
                context.blogs.Add(blog);
                context.SaveChanges();
#endif

                var post = new post
                {
                    blogs_id = blog.blogs_id,
                    posts_title = "Post1",
                    posts_text = "test text",
                    posts_username = "username",
                    posts_email = "username@email.com"
                };
#if NETFRAMEWORK
                context.posts.InsertOnSubmit(post);
                context.SubmitChanges();
#else
                context.posts.Add(post);
                context.SaveChanges();
#endif

                Assert.That(context.blogs.Count(), Is.EqualTo(1));
                Assert.That(context.posts.Single().posts_title, Is.EqualTo("Post1"));

                post.posts_title = "Post2";
#if NETFRAMEWORK
                context.SubmitChanges();
#else
                context.SaveChanges();
#endif
                Assert.That(context.posts.Single().posts_title, Is.EqualTo("Post2"));

#if NETFRAMEWORK
                context.posts.DeleteOnSubmit(post);
                context.SubmitChanges();
#else
                context.posts.Remove(post);
                context.SaveChanges();
#endif
                Assert.That(context.posts.Count(), Is.EqualTo(0));
            }
        }
    }
}
