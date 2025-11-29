using InventoryDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryDAL.Interface
{
    public interface IAccountDAL
    {
        Task CreateUserAsync(AppUser user);
        Task<bool> EmailExists(string email);
        Task<AppUser?> GetUserByEmailAsync(string email);

    }
}
