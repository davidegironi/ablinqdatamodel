using AB.LinqDataModelSample.Model.Entity;
using NUnit.Framework;
using System.Configuration;
using System.Linq;

namespace AB.LinqDataModelSample.Model.Test
{
    [TestFixture]
    public class ABLinqDataModelTest
    {
        private string ConnectionString => ConfigurationManager.AppSettings["ablinqdatamodeltestConnectionString"];

        [SetUp]
        public void ClearData()
        {
            using (var context = new DataClasses_ablinqdatamodeltestDataContext(ConnectionString))
            {
                context.posts.RemoveRange(context.posts.ToList());
                context.blogs.RemoveRange(context.blogs.ToList());
                context.SaveChanges();
            }
        }

        [Test]
        public void CanCreateReadUpdateAndDeleteBlogPost()
        {
            using (var context = new DataClasses_ablinqdatamodeltestDataContext(ConnectionString))
            {
                var blog = new blog
                {
                    blogs_title = "Blog1",
                    blogs_description = "test description"
                };
                context.blogs.Add(blog);
                context.SaveChanges();

                var post = new post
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
