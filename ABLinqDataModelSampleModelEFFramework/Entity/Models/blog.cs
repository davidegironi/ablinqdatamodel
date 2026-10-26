using System.Collections.Generic;

namespace AB.LinqDataModelSample.Model.Entity
{
    public class blog
    {
        public int blogs_id { get; set; }
        public string blogs_title { get; set; }
        public string blogs_description { get; set; }
        public virtual ICollection<post> posts { get; set; } = new HashSet<post>();
    }
}
