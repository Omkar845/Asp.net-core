using AutoMapper;
using InventoryBLL.Interface;
using InventoryDAL.Entities;
using InventoryDAL.Interface;
using Shared.Dtos;
using Shared.Exceptions;
using Shared.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryBLL
{
    public class AccountBLL : IAccountBLL
    {
        private readonly IAccountDAL _accountDAL;
        private readonly IMapper _mapper;
        private readonly IPasswordHasher _passwordHasher;

        public AccountBLL(IAccountDAL accountDAL, IMapper mapper, IPasswordHasher passwordHasher)
        {
            _accountDAL = accountDAL;
            _mapper = mapper;
            _passwordHasher = passwordHasher;
        }

        public async Task<AppUserDto> Register(RegisterDto register)
        {
            if (await _accountDAL.EmailExists(register.Email))
            {
                throw new EmailAlreadyExistsException(register.Email);
            }

            _passwordHasher.CreatePasswordHash(register.Password, out byte[] passwordHash, out byte[] passwordSalt);

            var user = _mapper.Map<AppUser>(register);
            user.PasswordHash = passwordHash;
            user.PasswordSalt = passwordSalt;

            await _accountDAL.CreateUserAsync(user);

            var member = _mapper.Map<AppUserDto>(user);
            return member;
        }


        public async Task<AppUserDto> Login(LoginDto login)
        {
            var user = await _accountDAL.GetUserByEmailAsync(login.Email);
            if (user == null)
            {
                throw new UnAuthorizedException("Invalid username or password.");
            }

            if (!_passwordHasher.VerifyPasswordHash(login.Password, user.PasswordHash, user.PasswordSalt))
            {
                throw new UnAuthorizedException("Invalid username or password.");
            }

            var member = _mapper.Map<AppUserDto>(user);
            return member;
        }
    }
}
