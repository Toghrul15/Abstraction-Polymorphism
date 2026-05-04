using System;
using System.Collections.Generic;
using System.Text;

namespace Abstraction___Polymorphism.Models
{
    public interface IAccount
    {
        bool PasswordChecker(string password);
        void ShowInfo();
    }
}
