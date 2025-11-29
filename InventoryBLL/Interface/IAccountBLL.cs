using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryBLL.Interface
{
    public interface IAccountBLL
    {
        Task<AppUserDto> Register(RegisterDto register);
        Task<AppUserDto> Login(LoginDto login);

    }
}
