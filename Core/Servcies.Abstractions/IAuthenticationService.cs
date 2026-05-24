using Shared.AuthenticationDtos;


namespace Services.Abstractions
{
    public interface IAuthenticationService
    {
        Task<string> ForgotPasswordAsync(ForgotPasswordDto dto);
        public Task<UserLoginResultDto> LoginAsync(LoginDto loginDto);
        public Task<UserRegisterResultDto> RegisterAsync(UserRegisterDto registerDto);
        Task ResetPasswordAsync(ResetPasswordDto dto);
    }

}