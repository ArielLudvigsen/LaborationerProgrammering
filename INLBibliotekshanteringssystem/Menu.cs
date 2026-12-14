using INLBibliotekshanteringssystem.Migrations;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Text;

namespace INLBibliotekshanteringssystem
{
    public class Menu
    {
        private AccountManager accountManager;
        private Account? loggedInAccount;
        private Library library;
        public Menu(AccountManager accountManager, Library library)
        {
            this.accountManager = accountManager;
            this.library = library;
        }
        public void ShowMenu()
        {
            bool runProgram = true; // Repeats "runProgram" program until condition = False.

            while (runProgram)
            {
                Console.WriteLine("_____ MENU _____");
                Console.WriteLine("[1] Log In");
                Console.WriteLine("[2] Create Account");
                Console.WriteLine("[3] Exit");
                Console.Write("Choose an alternative [1-3]: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("_____ LOG IN _____");
                        Login();
                        break;

                    case "2":
                        Console.WriteLine("_____ CREATE ACCOUNT _____");
                        CreateAccount();
                        break;

                    case "3":
                        Console.WriteLine("Program ending...\n_____ EXITING _____");
                        runProgram = false; // "runProgram" program False; Exits menu loop.
                        break;
                    default:
                        Console.WriteLine("Wrong input. Choose a number between [1-3]: ");
                        break;
                }

            }
        }
        private (string, string) AskForCredentials()
        {
            Console.WriteLine("Username: ");
            string username = Console.ReadLine();

            Console.WriteLine("Password: ");
            string password = Console.ReadLine();

            return (username, password);
        }

        private void Login()
        {
            if (accountManager.GetAccountAmount() == 0) //No Login available if the database contains 0 users.
            {
                Console.WriteLine("Failed login. No account exists. Please Create Account [2] to continue."); 
                return;
            }
            do
            {
                var (username, password) = AskForCredentials();

                loggedInAccount = accountManager.AccountLogin(username, password);
            } while (loggedInAccount == null);
            ShowMainMenu();
        }

        private void CreateAccount()
        {
            bool success; // success is True unless user tries to enter an already existing username. 
            do
            {
                var (username, password) = AskForCredentials();
                bool admin = false;//Assumes the new user is not an admin
                string adminAnswer;
                do
                {
                    Console.WriteLine("Are you an admin?[Y/N]: ");
                    adminAnswer = Console.ReadLine().Trim().ToUpper(); //User can enter high or lowercase y/n without issue - transforms all to uppercase.

                    if (adminAnswer != "Y" && adminAnswer != "N")
                    {
                        Console.WriteLine("Wrong input. Try again."); //User cannot enter any letter but y/n.
                    }
                } while (adminAnswer != "Y" && adminAnswer != "N");

                if (adminAnswer == "Y")
                {
                    admin = true; //The user IS an admin.
                }
                success = accountManager.AddUser(username, password, admin); //AccountManager assigns new username, new password and if admin-role is "true or false".

                if (success == false)
                {
                    Console.WriteLine("That username was already taken, please try again"); //Failsafe for double usernames - line 37.
                }

            } while (success == false);
            Console.WriteLine("User created."); // No duplicate user found - user is created in "accounts" list. 
        }

        private void ShowMainMenu() //Menu-ception
        {
            List<string> menuoptions = new List<string> { "Browse Books", "Rent Books", "Return Books" };
            if (loggedInAccount.Admin)
            {
                menuoptions.Add("Register Book");
                menuoptions.Add("Remove Book");
                menuoptions.Add("Update Book");
            }
            menuoptions.Add("Exit");

            bool isLoggedIn = true;
            while (isLoggedIn)
            {
                for (int i = 0; i < menuoptions.Count; i++)
                {
                    Console.WriteLine($"[{i + 1}] {menuoptions[i]}");
                }
                string choice = Console.ReadLine();

                if (choice == menuoptions.Count.ToString())
                {
                    Console.WriteLine("Logging out...\n_____ EXITING _____");
                    isLoggedIn = false; // "runProgram" program False; Exits menu loop.
                    loggedInAccount = null;
                    continue;
                }

                switch (choice)
                {
                    case "1": //Browse and Sort Books
                        {
                            bool browsing = true;
                            while (browsing)
                            {
                                Console.WriteLine("[1] All Books\n[2] Books sorted by title\n[3] Books sorted by author\n[4]Return to main menu");
                                string userchoice = Console.ReadLine();
                                List<Book> booklist = new List<Book>();

                                if (userchoice == "1")
                                {
                                    booklist = library.GetBookList();
                                    Console.WriteLine("List of books:");
                                    ShowBookList(booklist);
                                    Console.WriteLine("________________________");
                                }
                                else if (userchoice == "2")
                                {
                                    booklist = library.SortBookByTitle();
                                    Console.WriteLine("List of books sorted by title:");
                                    ShowBookList(booklist);
                                    Console.WriteLine("________________________");
                                }

                                else if (userchoice == "3")
                                {
                                    booklist = library.SortBookByAuthor();
                                    Console.WriteLine("List of books sorted by author:");
                                    ShowBookList(booklist);
                                    Console.WriteLine("________________________");
                                }

                                else if (userchoice == "4")
                                {
                                    browsing = false;
                                }
                                else
                                {
                                    Console.WriteLine("Invalid option.");
                                }
                                                                
                            }
                            break;
                        }


                    case "2": //Rent Books
                        {
                            List<Book> books = library.GetBookList();
                            Console.WriteLine("List of books: ");
                            ShowBookList(books);
                            bool bookrented = false;
                            do
                            {
                                Console.WriteLine("Enter the Book ID of the book you wish to rent: ");
                                string userchoice = Console.ReadLine();


                                bookrented = library.RentBook(int.Parse(userchoice), loggedInAccount.Id);
                            }
                            while (bookrented == false);
                            break;
                        }

                    case "3": //Return Books
                        {
                            List<Book> books = library.GetBookList();
                            Console.WriteLine("List of books: ");
                            ShowBookList(books);
                            bool bookreturned = false;
                            do
                            {
                                Console.WriteLine("Enter the Book ID of the book you wish to return: ");
                                string userchoice = Console.ReadLine();


                                bookreturned = library.ReturnBook(int.Parse(userchoice));
                            }
                            while (bookreturned == false);
                            break;
                            
                        }

                    case "4" when loggedInAccount.Admin: //Register Books
                        {
                            bool bookadded = false;
                            do
                            {
                                string title = GetBookProperty("title");

                                string author = GetBookProperty("author");

                                string isbn = GetBookProperty("ISBN");

                                bookadded = library.AddBook(title, author, isbn);
                            }
                            while (bookadded == false);
                            break;
                        }

                    case "5" when loggedInAccount.Admin: //Remove Books
                        {
                            bool bookremoved = false;
                            do
                            {

                                string title = GetBookProperty("title");

                                string author = GetBookProperty("author");

                                bookremoved = library.RemoveBook(title, author);
                            }
                            while (bookremoved == false);
                            break;
                        }

                    case "6" when loggedInAccount.Admin: //Update Books

                        {
                            string title = GetBookProperty("title");

                            Console.WriteLine("Enter the new title of the book. Press enter if you dont wish to update the title: ");
                            string? newtitle = Console.ReadLine();

                            Console.WriteLine("Enter the author of the book. Press enter if you dont wish to update the author: ");
                            string? author = Console.ReadLine();

                            Console.WriteLine("Enter the ISBN on the book. Press enter if you dont wish to update the ISBN: ");
                            string? isbn = Console.ReadLine();

                            if (string.IsNullOrEmpty(newtitle)) newtitle = null;
                            if (string.IsNullOrEmpty(author)) author = null;
                            if (string.IsNullOrEmpty(isbn)) isbn = null;

                            library.UpdateBook(title, author, isbn, newtitle);
                            break;
                        }

                    default:
                        Console.WriteLine("Wrong input. Choose a number.");
                        break;
                }
            }

        }
        private string GetBookProperty(string property)
        {
            Console.WriteLine($"Enter the {property} of the book: ");
            string value= Console.ReadLine();

            return value;
        }


        private void ShowBookList(List<Book> books)
        {
            for (int b = 0; b < books.Count; b++)
            {
                Console.WriteLine($"[{b + 1}]: {books[b].Title} by {books[b].Author}. Book ID = {books[b].Id}");
            }
        }
    }
}

