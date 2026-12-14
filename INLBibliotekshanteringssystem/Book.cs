using System;
using System.Collections.Generic;
using System.Text;

namespace INLBibliotekshanteringssystem
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string Isbn { get; set; }
        public bool Available { get; set; } = true;
        public Account? BorrowedBy { get; set; }
    
        public Book(string title, string author, string isbn)
        {
            Title = title;
            Author = author; 
            Isbn = isbn;
        }
    }
}
