using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using GenralProg.Data;
using GenralProg.Helpers;
using GenralProg.Models;
using System;
using System.Linq;

namespace GenralProg.Services
{
    public class AuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AuthService> _logger;

        public AuthService(ApplicationDbContext context, ILogger<AuthService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public User Login(string username, string password)
        {
            try
            {
                var user = _context.Users
                    .FirstOrDefault(u => u.Username == username && u.IsActive);

                if (user == null)
                {
                    _logger.LogWarning($"Login failed: User '{username}' not found or inactive");
                    return null;
                }

                if (!PasswordHelper.VerifyPassword(password, user.PasswordHash))
                {
                    _logger.LogWarning($"Login failed: Invalid password for user '{username}'");
                    return null;
                }

                // Update last login time
                user.LastLoginAt = DateTime.Now;
                _context.SaveChanges();

                _logger.LogInformation($"User '{username}' logged in successfully");
                return user;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error during login for user '{username}'");
                return null;
            }
        }

        public bool Register(string username, string password, string role)
        {
            try
            {
                // Check if username already exists
                if (_context.Users.Any(u => u.Username == username))
                {
                    _logger.LogWarning($"Registration failed: Username '{username}' already exists");
                    return false;
                }

                var user = new User
                {
                    Username = username,
                    PasswordHash = PasswordHelper.HashPassword(password),
                    Role = role,
                    IsActive = true,
                    CreatedAt = DateTime.Now,
                    LastPasswordChangeAt = DateTime.Now
                };

                _context.Users.Add(user);
                _context.SaveChanges();

                _logger.LogInformation($"User '{username}' registered successfully with role '{role}'");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error during registration for user '{username}'");
                return false;
            }
        }

        public bool ChangePassword(int userId, string oldPassword, string newPassword)
        {
            try
            {
                var user = _context.Users.Find(userId);
                if (user == null)
                {
                    _logger.LogWarning($"Password change failed: User ID '{userId}' not found");
                    return false;
                }

                if (!PasswordHelper.VerifyPassword(oldPassword, user.PasswordHash))
                {
                    _logger.LogWarning($"Password change failed: Invalid old password for user '{user.Username}'");
                    return false;
                }

                user.PasswordHash = PasswordHelper.HashPassword(newPassword);
                user.LastPasswordChangeAt = DateTime.Now;
                _context.SaveChanges();

                _logger.LogInformation($"Password changed successfully for user '{user.Username}'");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error during password change for user ID '{userId}'");
                return false;
            }
        }

        public bool DeactivateUser(int userId)
        {
            try
            {
                var user = _context.Users.Find(userId);
                if (user == null)
                {
                    _logger.LogWarning($"Deactivation failed: User ID '{userId}' not found");
                    return false;
                }

                user.IsActive = false;
                _context.SaveChanges();

                _logger.LogInformation($"User '{user.Username}' deactivated successfully");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error during user deactivation for user ID '{userId}'");
                return false;
            }
        }

        public bool ActivateUser(int userId)
        {
            try
            {
                var user = _context.Users.Find(userId);
                if (user == null)
                {
                    _logger.LogWarning($"Activation failed: User ID '{userId}' not found");
                    return false;
                }

                user.IsActive = true;
                _context.SaveChanges();

                _logger.LogInformation($"User '{user.Username}' activated successfully");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error during user activation for user ID '{userId}'");
                return false;
            }
        }
        public void ResetAdminPasswordForTest()
        {
            var user = _context.Users.FirstOrDefault(u => u.Username == "manager");
            if (user == null) return;

            user.PasswordHash = PasswordHelper.HashPassword("manag123");
            user.LastPasswordChangeAt = DateTime.Now;

            _context.SaveChanges();
        }
        
    }
}
