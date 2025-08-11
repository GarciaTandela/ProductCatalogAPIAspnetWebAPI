using ProductCatalogAPI.Models.DTO.Auth;

namespace ProductCatalogAPI.Services.Auth
{
    public interface IAuthService
    {
        Task<string> Login(LoginDTORequest body);
        Task<RegisterDTOResponse> Register(RegisterDTORequest body);
    }
}
