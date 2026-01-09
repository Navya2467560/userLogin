using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using StudentApi.Data;
using StudentApi.Models;
// your User model is under Student.Models namespace

namespace StudentApi.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class AuthController : ControllerBase
	{
		private readonly AppDbContext _context;

		private readonly IConfiguration _config;


		public AuthController(AppDbContext context, IConfiguration config) { 
			_context = context; 
			_config = config;
		}

		// POST: api/auth/register
		[HttpPost("register")]
		public IActionResult Register(User user)
		{
			if (_context.Users.Any(u => u.email == user.email))
			{
				return BadRequest("Email already exists.");
			}

			_context.Users.Add(user);
			_context.SaveChanges();
			return Ok(new { message = "User registered successfully", userId = user.id });
		}




		[HttpPost("login")]
		public IActionResult Login(User login)
		{
			var user = _context.Users
				.FirstOrDefault(u => u.email == login.email && u.password == login.password);

			if (user == null)
				return Unauthorized("Invalid email or password.");

			// Read the key from configuration
			var keyString = _config["Jwt:Key"];
			if (string.IsNullOrWhiteSpace(keyString))
			{
				return StatusCode(StatusCodes.Status500InternalServerError,
					"JWT key is missing or empty. Ensure Jwt:Key is configured for this environment.");
			}

			// Optional: log only the length (do NOT log the secret itself)
			Console.WriteLine($"[AuthController] Jwt:Key length = {keyString.Length}");

			// Create credentials
			var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyString));
			var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

			var claims = new[]
			{
		new Claim(ClaimTypes.Name, user.name ?? user.email),
		new Claim(ClaimTypes.Role, user.role ?? "Student")
	};

			var token = new JwtSecurityToken(
				issuer: _config["Jwt:Issuer"],
				audience: _config["Jwt:Audience"],
				claims: claims,
				expires: DateTime.UtcNow.AddHours(1), // prefer UTC
				signingCredentials: creds);

			return Ok(new
			{
				message = "Login successful",
				token = new JwtSecurityTokenHandler().WriteToken(token),
				role = user.role,
				expires = token.ValidTo
			});
		}




		//api/auth/users 
		[HttpGet("users")]
		public IActionResult GetUsers()
		{
			return Ok(_context.Users.ToList());
		}

		//api/auth/user/{id} 
		[HttpGet("user/{id}")]
		public IActionResult GetUserById(int id)
		{
			var user = _context.Users.Find(id);
			if(user == null) 
				return NotFound("User not found");

			return Ok(user);
		}
	}
}
