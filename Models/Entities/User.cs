using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FIleProject.Models.Enum;

namespace FIleProject.Models.Entities
{
    public class User : BaseEntity
    {
        public string Name;
        public string Email;
        public int Age;
        public string Address;
        public string PhoneNumber;
        public Gender Gender;

        public User(int id, string name, string email, Gender gender, int age, string address, string phoneNumber) : base(id)
        {
            Name = name;
            Email = email;
            Gender = gender;
            Age = age;
            Address = address;
            PhoneNumber = phoneNumber;
        }
    }
    
}