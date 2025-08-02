using AutoMapper;
using Library.Api.Dto;
using Library.Core.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Library.Api.Controllers
{
    public class AccountsController : ApiBaseController
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
       
        private readonly IMapper _mapper;

        public AccountsController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager
             , IMapper mapper)
        {
            _userManager = userManager;
            _signInManager = signInManager;
      
            _mapper = mapper;
        }
        //Register
        [HttpPost("Register")]
        public async Task<ActionResult<UserDto>> Register(RegisterDto registerDto)
        {
            if (CheckEmailExistAsync(registerDto.Email).Result.Value)
            {
                return BadRequest();

            }

            var User = new AppUser()
            {
                DisplayName = registerDto.DisplayName,
                Email = registerDto.Email,
                UserName = registerDto.Email.Split('@')[0],
                PhoneNumber = registerDto.PhoneNumber
            };
            var result = await _userManager.CreateAsync(User, registerDto.Passsword);
            if (!result.Succeeded) return BadRequest();
            var Retubed = new UserDtoo
            {
                DisplayName = User.DisplayName,
                Email = User.Email,
               


            };
            return Ok(Retubed);

        }
        //Login
        [HttpPost("Login")]
        public async Task<ActionResult<UserDto>> Login(LoginDto loginDto)
        {
            var User = await _userManager.FindByEmailAsync(loginDto.Email);
            if (User is null) return Unauthorized();
            var result = await _signInManager.CheckPasswordSignInAsync(User, loginDto.Password, false);
            if (!result.Succeeded) return Unauthorized();
            var Retubed = new UserDtoo
            {
                DisplayName = User.DisplayName,
                Email = User.Email,
            
            };
            return Ok(Retubed);
        }
        //GetCurrentUser
        [Authorize]
        [HttpGet("GetCurrentUser")]
        public async Task<ActionResult<UserDtoo>> GetCurrentUser()
        {
            var Email = User.FindFirstValue(ClaimTypes.Email);
            var user = await _userManager.FindByEmailAsync(Email);
            var ReturnedObject = new UserDtoo
            {
                DisplayName = user.DisplayName,
                Email = user.Email,
              
            };
            return Ok(ReturnedObject);

        }
        
       
        [HttpGet("EmailExist")]
        public async Task<ActionResult<bool>> CheckEmailExistAsync(string email)
        {
            //var user= await _userManager.FindByEmailAsync(email) ;
            //if (user is null) return false;
            //else return true;
            return await _userManager.FindByEmailAsync(email) is not null;
        }
    }
}
