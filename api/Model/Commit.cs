using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Model
{
    public class Commit
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;      
        public string Content { get; set; } = string.Empty;

        public DateTime CreatedOn { get; set; } = DateTime.Now; 
        //Navigation property
        public Stock? Stock { get; set; }
    }
}