namespace AB.LinqDataModelSample.Model.Entity
{
    public class post
    {
        public int posts_id { get; set; }
        public int blogs_id { get; set; }
        public string posts_title { get; set; }
        public string posts_text { get; set; }
        public string posts_username { get; set; }
        public string posts_email { get; set; }
        public virtual blog blog { get; set; }
    }
}
