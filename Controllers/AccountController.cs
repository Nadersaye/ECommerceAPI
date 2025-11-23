using CWebApplication.DTO;
using CWebApplication.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace CWebApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : BaseApiController
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _configuration;
        public AccountController(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IConfiguration configuration
            ) { 
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
        }

        [HttpPost("Register")]
        public  async Task<IActionResult> Register(RegisterDto register )
        {
            
            var existingUser = await _userManager.FindByEmailAsync(register.Email);
            if (existingUser != null)
            {
                return BadRequestResponse("User with this email already exists");
            }

            var existingUsername = await _userManager.FindByNameAsync(register.Username);
            if (existingUsername != null)
            {
                return BadRequestResponse("Username is already taken");
            }

            var user = new ApplicationUser
            {
                UserName = register.Username,
                Email = register.Email
            };
           var result= await _userManager.CreateAsync(user, register.Password);
            if (!result.Succeeded)
            {
                var errors = result.Errors
                    .GroupBy(e => DetermineErrorField(e.Code))
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(e => e.Description).ToArray()
                    );

                return ValidationErrorResponse(errors);
            }

            
            var responseData = new
            {
                user.Id,
                user.UserName,
                user.Email
            };

            return SuccessResponse(responseData, "User registered successfully");
        }
        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginDto login)
        {
            var user = await _userManager.FindByNameAsync(login.Username);
            if (user == null)
            {
                return BadRequestResponse("Invalid username or password");
            }
            var isPasswordValid = await _userManager.CheckPasswordAsync(user, login.Password);
            if (isPasswordValid) {
                //claims
                List<Claim> userClaims = new List<Claim>();
                //token generated Id change(Jwt predifend claims JIT)
                userClaims.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()));
                userClaims.Add(new Claim(ClaimTypes.NameIdentifier,user.Id));
                userClaims.Add(new Claim(ClaimTypes.Name, user.UserName!));
                userClaims.Add(new Claim(ClaimTypes.Email, user.Email!));
                var userRoles = await _userManager.GetRolesAsync(user);
                foreach (var role in userRoles)
                {
                    userClaims.Add(new Claim(ClaimTypes.Role, role));
                }

                var signingKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(_configuration["JWT:Key"]!)
                    );
                //
                SigningCredentials signingCredentials = new SigningCredentials(
                    signingKey,
                    SecurityAlgorithms.HmacSha256
                    );

                //Generate token
                JwtSecurityToken jwtSecurityToken = new JwtSecurityToken(
                    issuer: _configuration["JWT:ValidIssuer"],
                    audience: _configuration["JWT:ValidAudience"],
                    expires: DateTime.Now.AddHours(1),
                    claims: userClaims,
                    signingCredentials: signingCredentials
                    );
                var token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);
                var responseData = new
                {
                    Token = token,
                    Expiration = DateTime.Now.AddHours(1)
                };
                return SuccessResponse(responseData, "Login successful");

            }
            return BadRequestResponse("Invalid username or password");
        }
        private string DetermineErrorField(string errorCode)
        {
            if (errorCode.Contains("Password"))
                return "Password";
            if (errorCode.Contains("Email"))
                return "Email";
            if (errorCode.Contains("UserName"))
                return "Username";

            return "General";
        }

    }
}
