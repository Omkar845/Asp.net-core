using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Security
{
    public interface ITokenHelper
    {
        string CreateToken(AppUserDto user);
    }
}
