using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace INLBibliotekshanteringssystem
{
    public class Library
    {
        public LibraryContext librarydb;
        public Library(LibraryContext librarycontext)
        {
            librarydb = librarycontext;
        }

        public bool AddBook(string title, string author, string isbn)
        {
            if (librarydb.Books.Any(book => book.Isbn == isbn))
            {
                Console.WriteLine("Error. ISBN already exists.");
                return false;
            }
            if (title == "" || author == "" || isbn == "")
            {
                Console.WriteLine("Error. No title/author/ISBN added.");
                return false;
            }

            librarydb.Books.Add(new Book(title, author, isbn));
            librarydb.SaveChanges();
            Console.WriteLine($"{title} by {author} saved to the Library.");
            return true;
        }

        public bool RemoveBook(string title, string author)
        {
            Book? book = librarydb.Books.FirstOrDefault(book=>book.Title == title && book.Author == author);
            if (book==null)
            {
                Console.WriteLine("Book does not exist in the Library.");
                return false;
            }
            librarydb.Books.Remove(book);
            librarydb.SaveChanges();
            Console.WriteLine($"{title} by {author} was successfully removed from the Library.");
            return true;
        }

        public bool UpdateBook(string title, string? author, string? isbn, string? newtitle)
        {
            Book? book = librarydb.Books.FirstOrDefault(book => book.Title == title);
            if(book==null)
            {
                Console.WriteLine("Book does not exist in the Library.");
                return false;
            }
            if (author != null) book.Author = author;
            if (isbn != null) book.Isbn = isbn;
            if (newtitle != null) book.Title = newtitle;

            librarydb.Books.Update(book);
            librarydb.SaveChanges();
            Console.WriteLine($"{title} was updated.");
            return true;
        }

        public bool RentBook(int bookId, int userId)
        {
            Book? book = librarydb.Books.Find(bookId);
            if (book == null)
            {
                Console.WriteLine("The book does not exist in the library. Try again.");
                return false;
            }
            if (book.Available == false)
            {
                Console.WriteLine("The book is unavailable. Try renting a different book.");
                return false;
            }

            Account? account = librarydb.Accounts.Find(userId);
            if(account==null)
            {
                Console.WriteLine("Your user does not exist in the database.");
                return false;
            }
            book.Available = false;
            book.BorrowedBy = account;
            librarydb.Books.Update(book);
            librarydb.SaveChanges();
            Console.WriteLine("Book rented.");
            return true;
        }

        public bool ReturnBook(int bookId)
        {
            Book? book = librarydb.Books.Find(bookId);
            if (book==null)
            {
                Console.WriteLine("The book is not registered in the library. Try again.");
                return false;
            }

            book.Available = true;
            book.BorrowedBy = null;
            librarydb.Books.Update(book);
            librarydb.SaveChanges();
            Console.WriteLine("Book returned.");
            return true;
        }

        public List<Book> GetBookList()
        {
            return librarydb.Books.ToList();
        }
        public List<Book> SortBookByTitle()
        {
            return librarydb.Books.OrderBy(book => book.Title).ToList();
        }
        public List<Book> SortBookByAuthor()
        {
            return librarydb.Books.OrderBy(book => book.Author).ToList();
        }


    }
}
