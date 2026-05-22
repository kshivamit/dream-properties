using DreamProperties.Context;
using DreamProperties.Helper;
using DreamProperties.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DreamProperties.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDBContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(AppDBContext context, IConfiguration confiduration, IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _configuration = confiduration;
        }
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromForm] LoginModel loginModel) 
        {
            var hashedPassword = PasswordHasher.HashPassword(loginModel.Password);

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == loginModel.Username && u.Password == hashedPassword);

            if(user == null)
            {
                ViewBag.ErrorMessage = "Invalid Username or Password";
                return View();
            }

            var token = JwtTokenGenerator.GenerateToken(
                user.Username,
                _configuration["Jwt:Key"],
                _configuration["Jwt:Issuer"],
                _configuration["Jwt:Audience"]
                );

            //If using MVC with cookies, you can set the token as cookie
            Response.Cookies.Append("jwtToken", token, new CookieOptions
            {
                HttpOnly = true,
                Expires = DateTime.UtcNow.AddHours(1)
            });

            return Ok(new {token}); //Redirect to home page or any other page after successful login
        }
    }
}
