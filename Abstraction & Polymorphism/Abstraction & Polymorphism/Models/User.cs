using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Security;
using System.Text;

namespace Abstraction___Polymorphism.Models
{
    public class User : IAccount
    {
        private static int _id = 1;
        public int Id { get; private set; }
        public string Fullname { get; set; }
        public string Email {  get; private set; }
        private string _password;
        public string Password 
        { 
            get 
            {
                return _password;
            }
            set
            {
                if (PasswordChecker(value) != false)
                {
                    Console.WriteLine("Password does not fit our requirements");
                }
                else
                {
                    value = _password;
                }
            }
        }

        public User(string fullname, string email, string password)
        {
            _id++;
            Id = _id;
            Fullname = fullname;
            Email = email;
            Password = password;
        }

        public bool PasswordChecker(string password)
        {
            if (password.Length >= 8)
            {
                return true;
            }
            else if (password.Any(char.IsUpper))
            {
                return true;
            }
            else if (password.Any(char.IsLower))
            {
                return true;
            }
            else if (password.Any(char.IsDigit))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public void ShowInfo()
        {
            Console.WriteLine($"Id: {Id} || FullName: {Fullname} || Email: {Email}");
        }
    }
}
