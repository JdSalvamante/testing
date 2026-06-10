using Microsoft.EntityFrameworkCore;
using VINTA_VIP_Module.Data;
using VINTA_VIP_Module.Models;
using VINTA_VIP_Module.ViewModels;

namespace VINTA_VIP_Module.Services
{
    public class AdminService
    {
        private readonly AppDbContext _context;

        public AdminService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Admin>> GetAllAdmins()
        {
            return await _context.Admins.ToListAsync();
        }

        public async Task<List<Admin>> SearchAdmins(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return await GetAllAdmins();
            }

            var lowerQuery = query.ToLower();
            return await _context.Admins
                .Where(a => a.FirstName.ToLower().Contains(lowerQuery)
                         || a.LastName.ToLower().Contains(lowerQuery)
                         || a.Username.ToLower().Contains(lowerQuery))
                .ToListAsync();
        }

        public async Task<Admin?> GetAdminById(int id)
        {
            return await _context.Admins.FindAsync(id);
        }

        public async Task<Admin?> GetAdminByUsername(string username)
        {
            return await _context.Admins
                .FirstOrDefaultAsync(a => a.Username.ToLower() == username.ToLower());
        }

        public async Task<Admin> CreateAdmin(AdminViewModel model)
        {
            if (await GetAdminByUsername(model.Username) != null)
            {
                throw new InvalidOperationException($"Username '{model.Username}' is already taken.");
            }

            var admin = new Admin
            {
                FirstName = model.FirstName,
                MiddleName = model.MiddleName,
                LastName = model.LastName,
                Username = model.Username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password!),
                Status = model.Status,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            _context.Admins.Add(admin);
            await _context.SaveChangesAsync();
            return admin;
        }

        public async Task<Admin> UpdateAdmin(int id, AdminViewModel model)
        {
            var admin = await _context.Admins.FindAsync(id)
                ?? throw new InvalidOperationException($"Admin with ID {id} not found.");

            var existing = await _context.Admins
                .FirstOrDefaultAsync(a => a.Username.ToLower() == model.Username.ToLower() && a.Id != id);

            if (existing != null)
            {
                throw new InvalidOperationException($"Username '{model.Username}' is already taken.");
            }

            admin.FirstName = model.FirstName;
            admin.MiddleName = model.MiddleName;
            admin.LastName = model.LastName;
            admin.Username = model.Username;
            admin.Status = model.Status;
            admin.UpdatedAt = DateTime.Now;

            if (!string.IsNullOrWhiteSpace(model.Password))
            {
                admin.PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password);
            }

            _context.Admins.Update(admin);
            await _context.SaveChangesAsync();
            return admin;
        }

        public async Task DeleteAdmin(int id)
        {
            var admin = await _context.Admins.FindAsync(id)
                ?? throw new InvalidOperationException($"Admin with ID {id} not found.");

            _context.Admins.Remove(admin);
            await _context.SaveChangesAsync();
        }
    }
}
