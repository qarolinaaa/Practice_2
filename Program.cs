using System;
using System.Collections.Generic;
using System.Linq;

namespace UserManagementDemo
{
    public class User
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }

        public User(string name, string email, string role)
        {
            Name = name;
            Email = email;
            Role = role;
        }
    }

    public class UserManager
    {
        private List<User> users = new List<User>();

        public void AddUser(User user)
        {
            users.Add(user);
            Console.WriteLine($"User {user.Name} added.");
        }

        public void RemoveUser(string email)
        {
            var user = FindUser(email);
            if (user != null)
            {
                users.Remove(user);
                Console.WriteLine($"User {user.Name} removed.");
            }
            else
            {
                Console.WriteLine($"User with email {email} not found.");
            }
        }

        public void UpdateUser(string email, string newName, string newRole)
        {
            var user = FindUser(email);
            if (user != null)
            {
                user.Name = newName;
                user.Role = newRole;
                Console.WriteLine($"User {user.Email} updated.");
            }
            else
            {
                Console.WriteLine($"User with email {email} not found.");
            }
        }

        private User FindUser(string email)
        {
            return users.FirstOrDefault(u => u.Email == email);
        }

        public void ListUsers()
        {
            if (users.Count == 0)
            {
                Console.WriteLine("No users in the system.");
                return;
            }

            Console.WriteLine("Users in the system:");
            foreach (var u in users)
            {
                Console.WriteLine($"Name: {u.Name}, Email: {u.Email}, Role: {u.Role}");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            UserManager manager = new UserManager();

            manager.AddUser(new User("Alice", "alice@example.com", "Admin"));
            manager.AddUser(new User("Bob", "bob@example.com", "User"));

            manager.ListUsers();

            manager.UpdateUser("bob@example.com", "Robert", "Admin");
            manager.ListUsers();

            manager.RemoveUser("alice@example.com");
            manager.ListUsers();
        }
    }
}

