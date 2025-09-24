using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BookReview
{
    public class BookRepository
    {
        public static List<Book> books = new List<Book>
        {
            new Book{Id = 101, Title ="ABC", Author = "abc"},
            new Book{Id = 102, Title = "DEF", Author = "def"},
            new Book{Id = 103, Title ="GHI", Author="ghi"}
        };

        public static List<Book> GetAllBooks()
        {
            return books;
        }
        public static Book GetBookById(int id)
        {
            return books.FirstOrDefault(x => x.Id == id);
        }
    }
}