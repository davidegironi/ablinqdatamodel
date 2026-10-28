using NUnit.Framework;
using System.Configuration;
using System.Linq;
#if !NETFRAMEWORK
using Microsoft.EntityFrameworkCore;
#endif
#if NETFRAMEWORK
using AB.LinqDataModelSample.Model.Entity;
#else
using AB.LinqDataModelSample.Model.Entity.Context;
using AB.LinqDataModelSample.Model.Entity.Models;
#endif

namespace AB.LinqDataModelSample.Model.Test
{
    [TestFixture]
    public class ABLinqDataModelTest
    {
        private static tst_ablinqdatamodeltestContext CreateContext()
        {
#if NETFRAMEWORK
            return new tst_ablinqdatamodeltestContext();
#else
            var options = new DbContextOptionsBuilder<tst_ablinqdatamodeltestContext>().UseSqlServer(ConfigurationManager.AppSettings["ablinqdatamodeltestConnectionString"]).Options;
            return new tst_ablinqdatamodeltestContext(options);
#endif
        }

        [SetUp]
        public void ClearData()
        {
            using (var context = CreateContext())
            {
                context.posts.RemoveRange(context.posts.ToList());
                context.blogs.RemoveRange(context.blogs.ToList());
                context.SaveChanges();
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
            using (var context = CreateContext())
            {
                var blog = new blogs
                {
                    blogs_title = "Blog1",
                    blogs_description = "test description"
                };
                context.blogs.Add(blog);
                context.SaveChanges();

                var post = new posts
                {
                    blogs_id = blog.blogs_id,
                    posts_title = "Post1",
                    posts_text = "test text",
                    posts_username = "username",
                    posts_email = "username@email.com"
                };
                context.posts.Add(post);
                context.SaveChanges();

                Assert.That(context.blogs.Count(), Is.EqualTo(1));
                Assert.That(context.posts.Single().posts_title, Is.EqualTo("Post1"));

                post.posts_title = "Post2";
                context.SaveChanges();
                Assert.That(context.posts.Single().posts_title, Is.EqualTo("Post2"));

                context.posts.Remove(post);
                context.SaveChanges();
                Assert.That(context.posts.Count(), Is.EqualTo(0));
            }
        }
    }
}
