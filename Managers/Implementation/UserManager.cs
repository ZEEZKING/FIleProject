using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FIleProject.Managers.Interfaces;
using FIleProject.Models.Entities;
using FIleProject.Models.Enum;

namespace FIleProject.Managers.Implementation
{
    public class UserManager : IUserManager
    {
        //This is a writing to file project.
        private readonly List<User> users = new List<User>
        {
            new User(1, "Alice", "alice@gmail.com", Gender.male, 30, "123 Main St", "123-456-7890"),
        };

        public void AddUser(User user)
        {
            users.Add(user);
        }

        public User GetUserById(int id)
        {
            return users.FirstOrDefault(u => u.Id == id);
        }

        public IEnumerable<User> GetAllUsers()
        {
            return users;
        }

        // Writing to file logic would go here, such as saving the users list to a file.
        string path = @"C:\Users\user\Desktop\FIleProject\File\users.txt";
        public void SaveUsersToFile()
        {
            using (var writer = new StreamWriter(path, false))
            {
                foreach (var user in users)
                {
                    writer.WriteLine($"{user.Id},{user.Name},{user.Email},{user.Gender},{user.Age},{user.Address},{user.PhoneNumber}");
                }
            }
        }
        public void LoadUsersFromFile()
        {
            if (File.Exists(path))
            {
                using (var reader = new StreamReader(path))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        var parts = line.Split(',');
                        if (parts.Length == 7 && int.TryParse(parts[0], out int id) && Enum.TryParse(parts[3], out Gender gender))
                        {
                            var user = new User(
                                id,
                                parts[1],
                                parts[2],
                                gender,
                                int.Parse(parts[4]),
                                parts[5],
                                parts[6]
                            );
                            users.Add(user);
                        }
                        else
                        {
                            throw new FormatException("Invalid user data format in file.");
                        }
                    }
                }
            }
        }

        public void RegisterUser(string name, string email, int age, string address, string phoneNumber)
        {
            throw new NotImplementedException();
        }
    }                              
}