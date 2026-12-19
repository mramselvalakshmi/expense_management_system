
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace miniproject
{
    public class AuthenticationService
    {
        private string filePath = "users.txt";

        private List<User> users = new List<User>();

        public AuthenticationService()
        {
            LoadUsers();
        }

        // Load registered users
        private void LoadUsers()
        {
            if (!File.Exists(filePath))
                return;

            string[] lines = File.ReadAllLines(filePath);

            foreach (string line in lines)
            {
                string[] data = line.Split('|');

                if (data.Length == 4)
                {
                    User user = new User();

                    user.Name = data[0];
                    user.Email = data[1];
                    user.Salt = data[2];
                    user.PasswordHash = data[3];

                    users.Add(user);
                }
            }
        }

        // Register new user
        public bool Register(string name, string email, string password)
        {
            if (users.Any(u =>
                u.Email.Equals(email,
                StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("Email already registered!");
                return false;
            }

            string salt = GenerateSalt();
            string hash = HashPassword(password, salt);

            User user = new User();

            user.Name = name;
            user.Email = email;
            user.Salt = salt;
            user.PasswordHash = hash;

            users.Add(user);

            string record = name + "|" + email + "|" +
                            salt + "|" + hash;

            File.AppendAllText(filePath, record + Environment.NewLine);

            Console.WriteLine("Registration successful!");
            return true;
        }

        // Login user
        public bool Login(string email, string password)
        {
            User user = users.FirstOrDefault(u =>
                u.Email.Equals(email,
                StringComparison.OrdinalIgnoreCase));

            if (user == null)
            {
                Console.WriteLine("Email not found!");
                return false;
            }

            string enteredHash = HashPassword(password, user.Salt);

            if (enteredHash == user.PasswordHash)
            {
                Console.WriteLine("Login successful!");
                Console.WriteLine("Welcome, " + user.Name);
                return true;
            }

            Console.WriteLine("Invalid password!");
            return false;
        }

        // Generate random salt
        private string GenerateSalt()
        {
            byte[] bytes = new byte[16];

            using (RNGCryptoServiceProvider rng =
                new RNGCryptoServiceProvider())
            {
                rng.GetBytes(bytes);
            }

            return Convert.ToBase64String(bytes);
        }

        // Hash password
        private string HashPassword(string password, string salt)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(
                    salt + password);

                byte[] hash = sha.ComputeHash(bytes);

                return Convert.ToBase64String(hash);
            }
        }
    }
}
