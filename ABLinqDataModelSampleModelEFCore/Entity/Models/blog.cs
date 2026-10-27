using System;
using System.Collections.Generic;

#nullable disable

namespace AB.LinqDataModelSample.Model.Entity
{
    public partial class blog
    {
        public blog()
        {
            posts = new HashSet<post>();
        }

        public int blogs_id { get; set; }
        public string blogs_title { get; set; }
        public string blogs_description { get; set; }

        public virtual ICollection<post> posts { get; set; }
    }
}
