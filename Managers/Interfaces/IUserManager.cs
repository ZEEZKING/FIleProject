using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FIleProject.Models.Entities;

namespace FIleProject.Managers.Interfaces
{
    public interface IUserManager
    {
        void AddUser(User user);
        User GetUserById(int id);
        IEnumerable<User> GetAllUsers();
    }
}