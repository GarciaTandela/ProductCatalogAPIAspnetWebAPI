using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductCatalogAPI.Middlewares;
using ProductCatalogAPI.Models.DTO.Auth;
using ProductCatalogAPI.Services.Auth;
using ProductCatalogAPI.Utils.Exceptions;

namespace ProductCatalogAPI.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService authService;

        public AuthController(IAuthService authService)
        {
            this.authService = authService;
        }

        [HttpPost]
        [Route("/login")]
        [ValidateModel]
        public async Task<IActionResult> Login([FromBody] LoginDTORequest body)
        {
            var response = await this.authService.Login(body);
            return Ok(new { Message = response });
        }

        [HttpPost]
        [Route("/register")]
        [ValidateModel]
        public async Task<IActionResult> Register([FromBody] RegisterDTORequest body)
        {
            try
            {
                var response = await this.authService.Register(body);
                return Ok(response);
            }
            catch (DbUpdateException dbEx)
            {
                // Posso sempre usar o switch casa aqui para atender casos específicos de erros do DB
                var apiEx = dbEx.ToApiException();
                return Conflict(apiEx);
            }
        }

        [HttpGet]
        [Route("/userdata")]
        public async Task<IActionResult> GetUserData()
        {
            return Ok(new { Message = "User data retrieved successfully" });
        }

        [HttpPatch]
        [Route("/editdata/{userId:int}")]
        public async Task<IActionResult> UpdateUserData()
        {
            return Ok(new { Message = "User data updated successfully" });
        }
    }
}
