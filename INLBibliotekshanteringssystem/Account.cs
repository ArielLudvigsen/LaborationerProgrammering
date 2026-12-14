using System;
using System.Collections.Generic;
using System.Text;

namespace INLBibliotekshanteringssystem
{
    public class Account
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public bool Admin { get; set; }
        public Account(string username, string password, bool admin)
        {
            Username = username;
            Password = password;
            Admin = admin;
        }
    }
}
