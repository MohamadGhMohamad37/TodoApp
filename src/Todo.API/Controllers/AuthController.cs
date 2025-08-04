using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Todo.Infrastructure.Services;
using Todo.Infrastructure.Data;

namespace Todo.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<IdentityUser<Guid>> _userManager;
        private readonly SignInManager<IdentityUser<Guid>> _signInManager;
        private readonly JwtService _jwtService;
        private readonly RoleManager<IdentityRole<Guid>> _roleManager;

        public AuthController(
            UserManager<IdentityUser<Guid>> userManager,
            SignInManager<IdentityUser<Guid>> signInManager,
            JwtService jwtService,
            RoleManager<IdentityRole<Guid>> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _jwtService = jwtService;
            _roleManager = roleManager;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            var user = new IdentityUser<Guid>
            {
                UserName = request.Email,
                Email = request.Email
            };

            var result = await _userManager.CreateAsync(user, request.Password);

            if (result.Succeeded)
            {
                // تعيين الدور الافتراضي (Guest)
                await _userManager.AddToRoleAsync(user, "Guest");

                var token = _jwtService.GenerateToken(user.Id.ToString(), user.Email, "Guest");

                return Ok(new { Token = token, User = new { user.Id, user.Email, Role = "Guest" } });
            }

            return BadRequest(result.Errors);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);

            if (user == null)
                return Unauthorized("Invalid credentials");

            var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, false);

            if (result.Succeeded)
            {
                var roles = await _userManager.GetRolesAsync(user);
                var role = roles.FirstOrDefault() ?? "Guest";

                var token = _jwtService.GenerateToken(user.Id.ToString(), user.Email, role);

                return Ok(new { Token = token, User = new { user.Id, user.Email, Role = role } });
            }

            return Unauthorized("Invalid credentials");
        }

        [HttpPost("seed-roles")]
        public async Task<IActionResult> SeedRoles()
        {
            if (!await _roleManager.RoleExistsAsync("Owner"))
                await _roleManager.CreateAsync(new IdentityRole<Guid>("Owner"));

            if (!await _roleManager.RoleExistsAsync("Guest"))
                await _roleManager.CreateAsync(new IdentityRole<Guid>("Guest"));

            return Ok("Roles seeded successfully");
        }
    }

    public class RegisterRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class LoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
} 