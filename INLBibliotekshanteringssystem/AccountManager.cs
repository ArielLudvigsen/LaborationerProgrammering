using System;
using System.Collections.Generic;
using System.Text;

namespace INLBibliotekshanteringssystem
{
    public class AccountManager
    {
        private LibraryContext librarydb;
        public AccountManager(LibraryContext libraryContext)
        {
            librarydb = libraryContext;
        }

        public bool AddUser(string username, string password, bool admin)
        {
            if (librarydb.Accounts.Any(a => a.Username == username))//a=accounts
            {
                return false; //Username already exists - stops Method.
            }

            librarydb.Accounts.Add(new Account(username, password, admin));
            librarydb.SaveChanges();
            return true;//adds username, password and admin to accounts-list (account-details area Added to List).
        }

        public Account? AccountLogin(string username, string password)
        {
            Account? account = librarydb.Accounts.FirstOrDefault(a => a.Username == username);

            if (account==null||password!=account.Password)
            {
                Console.WriteLine("Wrong credentials. Try again.");
                return null;
            }
            Console.WriteLine($"Welcome to TUC Library {username}.");
            return account;
        }

        public int GetAccountAmount()
        {
            return librarydb.Accounts.Count();
        }
    }
}
