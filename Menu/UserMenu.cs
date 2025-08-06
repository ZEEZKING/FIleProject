using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FIleProject.Managers.Interfaces;
using FIleProject.Models.Entities;
using FIleProject.Models.Enum;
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
            Console.Write("Age: ");
            int age = int.Parse(Console.ReadLine());
            Console.Write("Address: ");
            string address = Console.ReadLine();
            Console.Write("Phone Number: ");
            string phoneNumber = Console.ReadLine();
            // _userManager.AddUser(new User(
            //     id: _userManager.GetAllUsers().Count() + 1, // Simple ID generation
            //     name: name,
            //     email: email,
            //     age: age,
            //     address: address,
            //     phoneNumber: phoneNumber, Gender.male));
            // Console.WriteLine("User registered successfully.");


        }    
    }
}