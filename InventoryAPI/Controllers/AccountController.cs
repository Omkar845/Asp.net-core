using InventoryBLL.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shared.Dtos;
using Shared.Security;

namespace InventoryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAccountBLL _accountBLL;
        private readonly ITokenHelper _tokenHelper;

        public AccountController(IAccountBLL accountBLL, ITokenHelper tokenHelper)
        {
            _accountBLL = accountBLL;
            _tokenHelper = tokenHelper;
        }


        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto register)
        {


            var user = await _accountBLL.Register(register);

            var userDto = new UserDto
            {
                Id = user.Id,
                Email = user.Email,
                DisplayName = user.DisplayName,
                Token = _tokenHelper.CreateToken(user)
            };

            return Ok(userDto);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto login)
        {

            var user = await _accountBLL.Login(login);

            var userDto = new UserDto
            {
                Id = user.Id,
                Email = user.Email,
                DisplayName = user.DisplayName,
                Token = _tokenHelper.CreateToken(user)
            };

            return Ok(userDto);

        }

    }
}
