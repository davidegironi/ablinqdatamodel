using AB.LinqDataModelSample.Model.Entity;
using NUnit.Framework;
using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;

namespace AB.LinqDataModelSample.Model.Test
{
    [TestFixture]
    public partial class ABLinqDataModelTest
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
        public void TestBasic()
        {
            AddTestData();

            //add a debug point here and profile using SQL Server profiler to look what's happens under the hood (i.e. looks at the SQL queries)

            post _post1 = new post();
            _post1.blogs_id = samplemodel.Blogs.FirstOrDefault(a => a.blogs_title == "Blog1").blogs_id;
            _post1.posts_title = "Post1";
            _post1.posts_text = "test text 1";
            _post1.posts_username = "username 010";
            _post1.posts_email = "username@email.com";
            samplemodel.Posts.Add(_post1);
            Assert.That(samplemodel.Posts.Count(), Is.EqualTo(1));

            post _post2 = new post();
            _post2.blogs_id = samplemodel.Blogs.FirstOrDefault(a => a.blogs_title == "Blog1").blogs_id;
            _post2.posts_title = "Post2";
            _post2.posts_text = "test text 2";
            _post2.posts_username = "username 001";
            _post2.posts_email = "username@email.com";
            samplemodel.Posts.Add(_post2);
            Assert.That(samplemodel.Posts.Count(), Is.EqualTo(2));

            post _post3 = new post();
            _post3.blogs_id = samplemodel.Blogs.FirstOrDefault(a => a.blogs_title == "Blog1").blogs_id;
            _post3.posts_title = "Post3";
            _post3.posts_text = "test text 3";
            _post3.posts_username = "username 002";
            _post3.posts_email = "username@email.com";
            samplemodel.Posts.Add(_post3);
            Assert.That(samplemodel.Posts.Count(), Is.EqualTo(3));

            samplemodel.Posts.Remove(_post3);
            Assert.That(samplemodel.Posts.Count(), Is.EqualTo(2));

            _post3 = new post();
            _post3.blogs_id = samplemodel.Blogs.FirstOrDefault(a => a.blogs_title == "Blog1").blogs_id;
            _post3.posts_title = "Post3";
            _post3.posts_text = "test text 3";
            _post3.posts_username = "username 002";
            _post3.posts_email = "username@email.com";
            samplemodel.Posts.Add(_post3);
            Assert.That(samplemodel.Posts.Count(), Is.EqualTo(3));

            _post1.posts_title = "Post2";
            samplemodel.Posts.Update(_post1);
            Assert.That(samplemodel.Posts.List(samplemodel.Posts.OrderBy(r => r.posts_title).ThenByDescending(r => r.posts_username)).FirstOrDefault().posts_username, Is.EqualTo("username 010"));
            Assert.That(samplemodel.Posts.List(samplemodel.Posts.OrderBy(r => r.posts_title).ThenBy(r => r.posts_username)).FirstOrDefault().posts_username, Is.EqualTo("username 001"));
            Assert.That(samplemodel.Posts.List(samplemodel.Posts.OrderByDescending(r => r.posts_title).ThenBy(r => r.posts_username)).FirstOrDefault().posts_username, Is.EqualTo("username 002"));

            Assert.That(samplemodel.Posts.List(r => r.posts_title.StartsWith("Po"), samplemodel.Posts.OrderBy(r => r.posts_title).ThenByDescending(r => r.posts_username)).FirstOrDefault().posts_username, Is.EqualTo("username 010"));
            Assert.That(samplemodel.Posts.List(r => r.posts_title.StartsWith("Po"), samplemodel.Posts.OrderBy(r => r.posts_title).ThenBy(r => r.posts_username)).FirstOrDefault().posts_username, Is.EqualTo("username 001"));
            Assert.That(samplemodel.Posts.List(r => r.posts_title.StartsWith("Po"), samplemodel.Posts.OrderByDescending(r => r.posts_title).ThenBy(r => r.posts_username)).FirstOrDefault().posts_username, Is.EqualTo("username 002"));

            Assert.That(samplemodel.Posts.List(samplemodel.Posts.OrderBy(r => r.posts_title).ThenByDescending(r => r.posts_username), 1).FirstOrDefault().posts_username, Is.EqualTo("username 010"));
            Assert.That(samplemodel.Posts.List(samplemodel.Posts.OrderBy(r => r.posts_title).ThenByDescending(r => r.posts_username), 1, 1).FirstOrDefault().posts_username, Is.EqualTo("username 001"));

            Assert.That(samplemodel.Posts.FirstOrDefault(samplemodel.Posts.OrderBy(r => r.posts_title).ThenByDescending(r => r.posts_username)).posts_username, Is.EqualTo("username 010"));
            Assert.That(samplemodel.Posts.FirstOrDefault(samplemodel.Posts.OrderBy(r => r.posts_title).ThenBy(r => r.posts_username)).posts_username, Is.EqualTo("username 001"));
            Assert.That(samplemodel.Posts.FirstOrDefault(samplemodel.Posts.OrderByDescending(r => r.posts_title).ThenBy(r => r.posts_username)).posts_username, Is.EqualTo("username 002"));

            Assert.That(samplemodel.Posts.FirstOrDefault(r => r.posts_title.StartsWith("Po"), samplemodel.Posts.OrderBy(r => r.posts_title).ThenByDescending(r => r.posts_username)).posts_username, Is.EqualTo("username 010"));
            Assert.That(samplemodel.Posts.FirstOrDefault(r => r.posts_title.StartsWith("Po"), samplemodel.Posts.OrderBy(r => r.posts_title).ThenBy(r => r.posts_username)).posts_username, Is.EqualTo("username 001"));
            Assert.That(samplemodel.Posts.FirstOrDefault(r => r.posts_title.StartsWith("Po"), samplemodel.Posts.OrderByDescending(r => r.posts_title).ThenBy(r => r.posts_username)).posts_username, Is.EqualTo("username 002"));

            _post1.posts_title = "Post1";
            samplemodel.Posts.Update(_post1);

            Assert.That(samplemodel.Posts.Count(), Is.EqualTo(3));
            Assert.That(samplemodel.Posts.Count(r => r.posts_title == "Post1"), Is.EqualTo(1));
            Assert.That(samplemodel.Posts.LongCount(), Is.EqualTo(3));
            Assert.That(samplemodel.Posts.LongCount(r => r.posts_title == "Post1"), Is.EqualTo(1));

            Assert.That(samplemodel.Posts.FirstOrDefault(r => r.posts_id == _post2.posts_id).posts_title, Is.EqualTo("Post2"));
            _post2.posts_title = "Post4";
            samplemodel.Posts.Update(_post2);
            Assert.That(samplemodel.Posts.FirstOrDefault(r => r.posts_id == _post2.posts_id).posts_title, Is.EqualTo("Post4"));
            _post2.posts_title = "Post2";
            samplemodel.Posts.Update(_post2);
            Assert.That(samplemodel.Posts.FirstOrDefault(r => r.posts_id == _post2.posts_id).posts_title, Is.EqualTo("Post2"));

            Assert.That(samplemodel.Posts.Any(r => r.posts_id == _post2.posts_id), Is.EqualTo(true));
            Assert.That(samplemodel.Posts.Any(r => r.posts_id == -1), Is.EqualTo(false));

            Assert.That((int)samplemodel.Posts.Sum(r => r.posts_title == "Post1", r => r.posts_id), Is.EqualTo(_post1.posts_id));
            Assert.That((int)samplemodel.Posts.Sum(r => r.posts_id), Is.EqualTo(_post1.posts_id + _post2.posts_id + _post3.posts_id));
            Assert.That(samplemodel.Posts.Sum(r => r.posts_title == "Post1", r => r.posts_id), Is.EqualTo(_post1.posts_id));
            Assert.That(samplemodel.Posts.Sum(r => r.posts_id), Is.EqualTo(_post1.posts_id + _post2.posts_id + _post3.posts_id));

            Assert.That((double)samplemodel.Posts.Average(r => r.posts_title == "Post1", r => r.posts_id), Is.EqualTo(_post1.posts_id));
            Assert.That((double)samplemodel.Posts.Average(r => (double)r.posts_id), Is.EqualTo(((double)_post1.posts_id + (double)_post2.posts_id + (double)_post3.posts_id) / 3));
            Assert.That(samplemodel.Posts.Average(r => r.posts_title == "Post1", r => r.posts_id), Is.EqualTo(_post1.posts_id));
            Assert.That(samplemodel.Posts.Average(r => (double)r.posts_id), Is.EqualTo(((double)_post1.posts_id + (double)_post2.posts_id + (double)_post3.posts_id) / 3));

            Assert.That((int)samplemodel.Posts.Min(r => r.posts_title == "Post1", r => r.posts_id), Is.EqualTo(_post1.posts_id));
            Assert.That((int)samplemodel.Posts.Min(r => r.posts_id), Is.EqualTo(_post1.posts_id));
            Assert.That(samplemodel.Posts.Min(r => r.posts_title == "Post1", r => r.posts_id), Is.EqualTo(_post1.posts_id));
            Assert.That(samplemodel.Posts.Min(r => r.posts_id), Is.EqualTo(_post1.posts_id));

            Assert.That((int)samplemodel.Posts.Max(r => r.posts_title == "Post1", r => r.posts_id), Is.EqualTo(_post1.posts_id));
            Assert.That((int)samplemodel.Posts.Max(r => r.posts_id), Is.EqualTo(_post3.posts_id));
            Assert.That(samplemodel.Posts.Max(r => r.posts_title == "Post1", r => r.posts_id), Is.EqualTo(_post1.posts_id));
            Assert.That(samplemodel.Posts.Max(r => r.posts_id), Is.EqualTo(_post3.posts_id));
        }

        [Test]
        public void Test1()
        {
            AddTestData();

            post _post = null;

            //add post
            _post = new post();
            Assert.IsFalse(samplemodel.Posts.CanAdd(_post));

            _post.blogs_id = samplemodel.Blogs.FirstOrDefault(a => a.blogs_title == "Blog1").blogs_id;
            _post.posts_title = "Post1";
            _post.posts_text = "test text 1";
            _post.posts_username = "username";
            _post.posts_email = "username@email.com";

            _post.posts_title = "Post1<";
            Assert.IsFalse(samplemodel.Posts.CanAdd(_post));

            _post.posts_title = "Post1";
            Assert.IsTrue(samplemodel.Posts.CanAdd(_post));
            samplemodel.Posts.Add(_post);

            Assert.That(samplemodel.Posts.Count(), Is.EqualTo(1));

            //edit post1
            _post = samplemodel.Posts.FirstOrDefault(a => a.posts_title == "Post1");
            _post.blogs_id = samplemodel.Blogs.FirstOrDefault(a => a.blogs_title == "Blog1").blogs_id;
            _post.posts_title = "Post1";
            _post.posts_text = "test text 2";
            _post.posts_username = "username";
            _post.posts_email = "username@email.com";
            samplemodel.Posts.Update(_post);

            Assert.That(samplemodel.Posts.FirstOrDefault(a => a.posts_title == "Post1").posts_text, Is.EqualTo("test text 2"));

            //edit post1
            _post = samplemodel.Posts.FirstOrDefault(a => a.posts_title == "Post1");
            _post.blogs_id = samplemodel.Blogs.FirstOrDefault(a => a.blogs_title == "Blog1").blogs_id;
            _post.posts_title = "Post1";
            _post.posts_text = "test text 3";
            _post.posts_username = "username";
            _post.posts_email = "username@email.com";

            Assert.That(samplemodel.Posts.FirstOrDefault(a => a.posts_title == "Post1").posts_text, Is.Not.EqualTo("test text 3"));

            samplemodel.Posts.Update(_post);

            Assert.That(samplemodel.Posts.FirstOrDefault(a => a.posts_title == "Post1").posts_text, Is.EqualTo("test text 3"));

            samplemodel.Posts.Remove(_post);

            Assert.That(samplemodel.Posts.Count(a => a.posts_id == _post.posts_id), Is.EqualTo(0));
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

            _post.blogs_id = samplemodel.Blogs.FirstOrDefault(a => a.blogs_title == "Blog1").blogs_id;
            Assert.IsTrue(samplemodel.Posts.Add(ref errors, ref exceptionTrace, _post));
            Assert.That(errors.Length, Is.EqualTo(0));
            Assert.IsTrue(String.IsNullOrEmpty(exceptionTrace));

            //edit post1
            _post = samplemodel.Posts.FirstOrDefault(a => a.posts_title == "Post1");
            _post.blogs_id = -1;
            Assert.IsFalse(samplemodel.Posts.Update(ref errors, ref exceptionTrace, _post));
            Assert.That(errors.Length, Is.EqualTo(0));
            Assert.IsTrue(!String.IsNullOrEmpty(exceptionTrace));

            _post.blogs_id = samplemodel.Blogs.FirstOrDefault(a => a.blogs_title == "Blog1").blogs_id;
            Assert.IsTrue(samplemodel.Posts.Update(ref errors, ref exceptionTrace, _post));
            Assert.That(errors.Length, Is.EqualTo(0));
            Assert.IsTrue(String.IsNullOrEmpty(exceptionTrace));
        }


    }
}
