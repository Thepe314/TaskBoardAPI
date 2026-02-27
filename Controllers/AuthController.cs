using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Task_Board_Api.Models.TaskBoardUser;
using Task_Board_Api.Repository;
using Task_Board_Api.Service;
using TASKBOARD.Models.Auth;




namespace Task_Board_Api.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    public class AuthController : ControllerBase
    {
        //readonly 
        private readonly IUserRepository _uRepo;

          private readonly ITokenService _tokenService;


        public AuthController(IUserRepository uRepo, ITokenService tokenService)
        {
            _uRepo = uRepo;
            _tokenService=tokenService;


        }

        //Sign up and create new user
        [HttpPost("signup")]
        public async Task<IActionResult> Signup (SignupDto signupDto)
        {
            //Hashing the password
            string signedPassword = BCrypt.Net.BCrypt.HashPassword(signupDto.Password);

            //map dto to entity
           var user = new User
           {
               Email = signupDto.Email,
               username = signupDto.Username,
               Password = signedPassword

           };

           await _uRepo.CreateUser(user);

           return Ok(new{Message ="User has successfully registered"});

        }

        //Login a user
        [HttpPost("login")]
        public async Task<IActionResult> Login (LoginDto loginDto)
        {
            //1. Fetch user by email
            var user = await _uRepo.GetByUserEmail(loginDto.Email);

            if(user == null)
            {
                return Unauthorized(new{Message ="Email or password is incorrect"});
            }

            //2.Verify Password using Brcrypt
            if(!BCrypt.Net.BCrypt.Verify(loginDto.Password,user.Password))
            {
                return Unauthorized(new{Message ="Email or password is incorrect"});
            }

            //3.Generate jwt token
             var token = _tokenService.CreateToken(user);

           //4.Return Ok

           return Ok(new{Message ="User has successfully logged in"});

        }


    }
}