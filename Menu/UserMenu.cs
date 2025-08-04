using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FIleProject.Managers.Interfaces;
// using FIleProject.Managers.Interfaces;

namespace FIleProject.Menu
{
    public class UserMenu
    {
        private readonly IUserManager _userManager;
        public UserMenu(IUserManager userManager)
        {
            _userManager = userManager;
        }

        public void RegisterUser()
        {
            Console.WriteLine("Enter User Details:");
            Console.Write("Name: ");
            string name = Console.ReadLine();
            Console.Write("Email: ");
            string email = Console.ReadLine();
        }    
    }
}