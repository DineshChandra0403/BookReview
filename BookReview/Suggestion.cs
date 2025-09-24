using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BookReview
{
    public class Suggestion
    {
        public int BookId { get; set; }
        public string Name { get; set; }
        public string Email {  get; set; }
        public int Rating {  get; set; }
        public DateTime Timestamp { get; set; }

    }
}