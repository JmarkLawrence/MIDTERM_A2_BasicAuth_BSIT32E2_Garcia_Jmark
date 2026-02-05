using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MIDTERM_A2_BasicAuth_BSIT32E2_Ga_RonanJustine.Data;
using MIDTERM_A2_BasicAuth_BSIT32E2_Ga_RonanJustine.Models;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;

namespace MIDTERM_A2_BasicAuth_BSIT32E2_Ga_RonanJustine.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;

        public AuthController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet("login")]
        public async Task<IActionResult> Login(string username, string password)
        {
            var user = _db.Users.SingleOrDefault(x => x.Username == username && x.Password == password);
            if (user == null) return Unauthorized("Invalid Credentials");

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var identity = new ClaimsIdentity(claims, "Oreo");
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync("Oreo", principal);

            return Ok("Logged In");
        }

        [HttpGet("logout")]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("Oreo");
            return Ok("Logged Out");
        }

        [HttpGet("secure")]
        public IActionResult GetSecure()
        {
            var user = GetBasicAuthUser();

            // Null check for user
            if (user == null) return Unauthorized("Invalid Credentials");

            if (string.IsNullOrWhiteSpace(user.Role)) return NotFound("Role not found");

            return Ok($"Hello {user.Username}, Role: {user.Role}, you are accessing secure data!");
        }

       
        //  Basic Auth Logic
        private User? GetBasicAuthUser()
        {
            if (!Request.Headers.ContainsKey("Authorization"))
                return null;

            try
            {
                var authHeader = AuthenticationHeaderValue.Parse(Request.Headers["Authorization"]);
                var credentialBytes = Convert.FromBase64String(authHeader.Parameter!);
                var credentials = Encoding.UTF8.GetString(credentialBytes).Split(':', 2);

                var username = credentials[0];
                var password = credentials[1];

                // Fetch user from database
                var user = _db.Users.SingleOrDefault(u =>
                    u.Username == username && u.Password == password);

                return user;
            }
            catch
            {
                return null;
            }
        }
    }
}