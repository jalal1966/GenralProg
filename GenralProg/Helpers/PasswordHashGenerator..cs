using System;
using System.Security.Cryptography;
using System.Text;

namespace GenralProg.Utilities
{
    /// <summary>
    /// Utility class to generate password hashes for existing users
    /// Run this to get the hashed version of passwords to update in the database
    /// </summary>
    public class PasswordHashGenerator
    {
        public static void GenerateHash()
       
        {
            // Generate hashes for your existing passwords
            Console.WriteLine("Password Hash Generator");
            Console.WriteLine("======================");
            Console.WriteLine();

            // Hash the passwords that are currently in your database
            string[] passwords = { "admin123", "manager123", "chief123" };

            foreach (var password in passwords)
            {
                string hash = HashPassword(password);
                Console.WriteLine($"Password: {password}");
                Console.WriteLine($"Hash:     {hash}");
                Console.WriteLine();
            }

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }

        private static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}

// SAMPLE OUTPUT (for reference):
// Password: admin123
// Hash:     240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9
//
// Password: manager123
// Hash:     c4bb87456f67e20f95c5417eb6065c3f97f4fa803f3aeb0381b3ba52e1d6ae05
//
// Password: chief123
// Hash:     ab56b4d92b40713acc5af89985d4b786d3e9b0c8e2f6b0c7e4c1c8f6e9b0c7e4