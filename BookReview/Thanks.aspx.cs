using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BookReview
{
    public partial class Thanks : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string name = "";
            int cnt = 0;
            HttpCookie cookie = Request.Cookies["UserName"];
            if(cookie != null)
            {
                name = cookie.Value;
            }
            if (Application["TotalSuggestion"] != null)
            {
                cnt = (int)Application["TotalSuggestion"];
            }
            lblThanks.Text = "Thank you, " + name;
            lblMsg.Text = "Your suggestion has been recorded";
            lblCount.Text = "Total number of suggestion so far "+cnt;
        }
    }
}