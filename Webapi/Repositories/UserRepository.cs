using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Webapi.Data;
using Webapi.Entities;
using Webapi.Interfaces;

namespace Webapi.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<AppUser?> GetUserByUsernameAsync(string username)
        {
            try
            {
                return await _context.Users.FirstOrDefaultAsync(u => u.UserName == username);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading user data: {ex.Message}");
                return null;
            }
        }

        public async Task SaveUserAsync(AppUser user)
        {
            try
            {
                // Check if username already exists
                var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.UserName == user.UserName);

                if (existingUser != null)
                    throw new Exception("username already exists");

                // Generate new ID if not provided
                if (user.Id == Guid.Empty)
                {
                    user.Id = Guid.NewGuid();
                }

                _context.Users.Add(user);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving user data: {ex.Message}");
                throw;
            }
        }
    }
}
