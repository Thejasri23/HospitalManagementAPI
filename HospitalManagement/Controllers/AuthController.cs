using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using HospitalManagementSystem.Services;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // 📝 Register user
        [HttpPost("register")]
        [AllowAnonymous]
        public IActionResult Register([FromBody] RegisterRequest request)
        {
            if (string.IsNullOrEmpty(request.Username) ||
                string.IsNullOrEmpty(request.Password) ||
                string.IsNullOrEmpty(request.Role))
            {
                return BadRequest("All fields are required");
            }

            var result = _authService.Register(request.Username, request.Password, request.Role);

            if (!result)
            {
                return BadRequest("User already exists");
            }

            return Ok("User registered successfully");
        }

        // 🔓 Public login
        [HttpPost("login")]
        [AllowAnonymous]
        public IActionResult Login(string username, string password)
        {
            var token = _authService.Login(username, password);

            if (string.IsNullOrEmpty(token))
            {
                return Unauthorized("Invalid username or password");
            }

            return Ok(new { Token = token });
        }

        // 🔐 Only Admin
        [HttpGet("admin")]
        [Authorize(Policy = "AdminOnly")]
        public IActionResult Admin()
        {
            return Ok("Welcome Admin");
        }

        // 🔐 Only Doctor
        [HttpGet("doctor")]
        [Authorize(Policy = "DoctorOnly")]
        public IActionResult Doctor()
        {
            return Ok("Welcome Doctor");
        }

        // 🔐 Only Patient
        [HttpGet("patient")]
        [Authorize(Policy = "PatientOnly")]
        public IActionResult Patient()
        {
            return Ok("Welcome Patient");
        }

        // 🔐 Doctor OR Admin
        [HttpGet("shared")]
        [Authorize(Policy = "DoctorOrAdmin")]
        public IActionResult Shared()
        {
            return Ok("Welcome Doctor or Admin");
        }
    }
}