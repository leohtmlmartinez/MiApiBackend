using MiApp.Application.DTOs;
using MiApp.Application.Interfaces;

namespace MiApp.Application.UseCases.Auth;

public class LoginUseCase
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;

    public LoginUseCase(IUserRepository userRepository, ITokenService tokenService)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
    }

    public async Task<LoginResponse?> ExecuteAsync(LoginRequest request)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email);

        if (user == null || user.Password != request.Password)
        {
            return null;
        }

        return new LoginResponse
        {
            Token = _tokenService.GenerateToken(user)
        };
    }
}
