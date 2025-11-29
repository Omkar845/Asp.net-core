using InventoryDAL.Data;
using InventoryDAL.Entities;
using InventoryDAL.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryDAL
{
    public class AccountDAL : IAccountDAL
    {
        private readonly InventoryDbContext _db;

        public AccountDAL(InventoryDbContext db)
        {
            _db = db;
        }

        public async Task CreateUserAsync(AppUser user)
        {

            _db.Users.Add(user);
            await _db.SaveChangesAsync();
        }

        public async Task<bool> EmailExists(string email)
        {
            return await _db.Users.AnyAsync(u => u.Email.ToLower() == email.ToLower());
        }

        public async Task<AppUser?> GetUserByEmailAsync(string email)
        {
            return await _db.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
        }
    }
}
