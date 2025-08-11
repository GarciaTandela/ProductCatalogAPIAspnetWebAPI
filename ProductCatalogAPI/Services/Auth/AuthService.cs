using AutoMapper;
using Azure.Core;
using ProductCatalogAPI.Models.Domain;
using ProductCatalogAPI.Models.DTO.Auth;
using ProductCatalogAPI.Repositories;
using ProductCatalogAPI.Utils;
using ProductCatalogAPI.Utils.Exceptions;

namespace ProductCatalogAPI.Services.Auth
{
    public class AuthService: IAuthService
    {
        private readonly IUserRepository userRepository;
        private readonly IMapper mapper;
        private readonly UtilsIndex utils;

        public AuthService(IUserRepository userRepository,IMapper mapper, UtilsIndex utils)
        {
            this.userRepository = userRepository;
            this.mapper = mapper;
            this.utils = utils;
        }
        public async Task<string> Login(LoginDTORequest body)
        {

            User? userData = await this.userRepository.FirstOrDefaultAsync(user => user.Email == body.Email);

            if (userData == null || userData.Password != body.Password)
            {
                throw ApiException.NotFound("Email ou senha incorrecta");
            }

            string accessToken = utils.Security.generateToken(userData);

            return accessToken;
        }

        public async Task<RegisterDTOResponse> Register(RegisterDTORequest body)
        {
            User? userExists = await this.userRepository.FirstOrDefaultAsync(user => user.Email == body.Email);

            if (userExists != null)
            {
                throw ApiException.Conflict("Esse email já se encontra cadastrado na plataforma");
            }

            User userData = this.mapper.Map<User>(body);

            User createdUser = await this.userRepository.CreateUser(userData);

            RegisterDTOResponse response = this.mapper.Map<RegisterDTOResponse>(createdUser);

            return response;
        }
    }
}
