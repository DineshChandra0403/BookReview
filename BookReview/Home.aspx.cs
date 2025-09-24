using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BookReview
{
    public partial class Home : System.Web.UI.Page
    {
        static List<Book> book = BookRepository.books;
        protected void Page_Load(object sender, EventArgs e)
        {
            GridView1.DataSource = book;
            GridView1.DataBind();
            Count();
        }

        public void Count()
        {
            Application.Lock();
            if (Application["TotalSuggestion"] == null)
            {
                Application["TotalSuggestion"] = 1;
            }
            else
            {
                Application["TotalSuggestion"] = (int)Application["TotalSuggestion"] + 1;
            }
            Application.UnLock();
        }
    }
}