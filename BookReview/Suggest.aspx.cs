using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BookReview
{
    public partial class Suggest : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(Request.QueryString["id"]);
            var books = BookRepository.GetBookById(id);
            lblMsg.Text = books.Title + " by " + books.Author;
            if(!IsPostBack)
            LoadRating();
        }
        public void LoadRating()
        {
            ddlRating.Items.Add("1");
            ddlRating.Items.Add("2");
            ddlRating.Items.Add("3");
            ddlRating.Items.Add("4");
            ddlRating.Items.Add("5");
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            HttpCookie mycookie = new HttpCookie("UserName");
            mycookie.Value = tbName.Text;
            Response.Cookies.Add(mycookie);
            Response.Redirect("Thanks");
        }
    }
}