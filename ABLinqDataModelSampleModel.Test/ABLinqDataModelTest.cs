using AB.LinqDataModelSample.Model.Entity;
using NUnit.Framework;
using System;
using System.Linq;
using System.Configuration;
using System.Data.SqlClient;
using System.Data.Linq;

namespace AB.LinqDataModelSample.Model.Test
{
    [TestFixture]
    public class ABLinqDataModelTest
    {
        ABLinqDataModelSampleModel samplemodel = null;

        public ABLinqDataModelTest()
        {
            samplemodel = new ABLinqDataModelSampleModel(ConfigurationManager.AppSettings["ablinqdatamodeltestConnectionString"]);

            AddTestData();
        }

        public void ClearData()
        {
            SqlConnection sqlConnection = new SqlConnection();
            sqlConnection.ConnectionString = ConfigurationManager.AppSettings["ablinqdatamodeltestConnectionString"];
            sqlConnection.Open();

            new SqlCommand(@"DELETE FROM footertextdesc", sqlConnection).ExecuteNonQuery();
            new SqlCommand(@"DELETE FROM footertext", sqlConnection).ExecuteNonQuery();
            new SqlCommand(@"DELETE FROM tagsextradetached", sqlConnection).ExecuteNonQuery();
            new SqlCommand(@"DELETE FROM tagsextra", sqlConnection).ExecuteNonQuery();
            new SqlCommand(@"DELETE FROM poststotags", sqlConnection).ExecuteNonQuery();
            new SqlCommand(@"DELETE FROM tags", sqlConnection).ExecuteNonQuery();
            new SqlCommand(@"DELETE FROM comments", sqlConnection).ExecuteNonQuery();
            new SqlCommand(@"DELETE FROM posts", sqlConnection).ExecuteNonQuery();
            new SqlCommand(@"DELETE FROM blogs", sqlConnection).ExecuteNonQuery();
        }

        public void AddTestData()
        {
            ClearData();

            blog _blog = null;

            //add blog
            _blog = new blog();
            _blog.blogs_title = "Blog1";
            _blog.blogs_description = "test description";
            samplemodel.Blogs.Add(_blog);
        }

        [Test]
        public void Test1()
        {
            AddTestData();

            post _post = null;

            //add post
            _post = new post();
            Assert.IsFalse(samplemodel.Posts.CanAdd(_post));

            _post.blogs_id = samplemodel.Blogs.List(a => a.blogs_title == "Blog1").FirstOrDefault().blogs_id;
            _post.posts_title = "Post1";
            _post.posts_text = "test text 1";
            _post.posts_username = "username";
            _post.posts_email = "username@email.com";

            _post.posts_title = "Post1<";
            Assert.IsFalse(samplemodel.Posts.CanAdd(_post));

            _post.posts_title = "Post1";
            Assert.IsTrue(samplemodel.Posts.CanAdd(_post));
            samplemodel.Posts.Add(_post);

            Assert.That(samplemodel.Posts.List().Count(), Is.EqualTo(1));

            //edit post1
            _post = samplemodel.Posts.List(a => a.posts_title == "Post1").FirstOrDefault();
            _post.blogs_id = samplemodel.Blogs.List(a => a.blogs_title == "Blog1").FirstOrDefault().blogs_id;
            _post.posts_title = "Post1";
            _post.posts_text = "test text 2";
            _post.posts_username = "username";
            _post.posts_email = "username@email.com";
            samplemodel.Posts.Update(_post);

            Assert.That(samplemodel.Posts.List(a => a.posts_title == "Post1").FirstOrDefault().posts_text, Is.EqualTo("test text 2"));

            //edit post2
            _post = samplemodel.Posts.List(a => a.posts_title == "Post1").FirstOrDefault();
            _post.blogs_id = samplemodel.Blogs.List(a => a.blogs_title == "Blog1").FirstOrDefault().blogs_id;
            _post.posts_title = "Post1";
            _post.posts_text = "test text 3";
            _post.posts_username = "username";
            _post.posts_email = "username@email.com";

            Assert.That(samplemodel.Posts.List(a => a.posts_title == "Post1").FirstOrDefault().posts_text, Is.Not.EqualTo("test text 3"));

            samplemodel.Posts.Update(_post);

            Assert.That(samplemodel.Posts.List(a => a.posts_title == "Post1").FirstOrDefault().posts_text, Is.EqualTo("test text 3"));

            samplemodel.Posts.Remove(_post);

            Assert.That(samplemodel.Posts.List(a => a.posts_id == _post.posts_id).Count, Is.EqualTo(0));
        }

        [Test]
        public void TestExceptionFree1()
        {
            AddTestData();

            string[] errors = null;
            string exceptionTrace = null;

            post _post = null;

            //add post
            _post = new post();
            _post.posts_title = "Post1";
            _post.posts_text = "test text 1";
            _post.posts_username = "username";
            _post.posts_email = "username@email.com";

            Assert.IsFalse(samplemodel.Posts.Add(ref errors, ref exceptionTrace, _post));
            Assert.That(errors.Length, Is.EqualTo(0));
            Assert.IsTrue(!String.IsNullOrEmpty(exceptionTrace));

            _post.blogs_id = samplemodel.Blogs.List(a => a.blogs_title == "Blog1").FirstOrDefault().blogs_id;
            Assert.IsTrue(samplemodel.Posts.Add(ref errors, ref exceptionTrace, _post));
            Assert.That(errors.Length, Is.EqualTo(0));
            Assert.IsTrue(String.IsNullOrEmpty(exceptionTrace));
            
            //edit post1
            _post = samplemodel.Posts.List(a => a.posts_title == "Post1").FirstOrDefault();
            _post.blogs_id = -1;
            Assert.IsFalse(samplemodel.Posts.Update(ref errors, ref exceptionTrace, _post));
            Assert.That(errors.Length, Is.EqualTo(0));
            Assert.IsTrue(!String.IsNullOrEmpty(exceptionTrace));

            _post.blogs_id = samplemodel.Blogs.List(a => a.blogs_title == "Blog1").FirstOrDefault().blogs_id;
            Assert.IsTrue(samplemodel.Posts.Update(ref errors, ref exceptionTrace, _post));
            Assert.That(errors.Length, Is.EqualTo(0));
            Assert.IsTrue(String.IsNullOrEmpty(exceptionTrace));
        }


    }
}
