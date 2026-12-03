
using HermesExpress.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace HermesExpress.Services
{
    public interface IAccountService
    {
        Task<IdentityResult> RegisterAsync(
            RegisterViewModel model);

        Task<SignInResult> LoginAsync(
            LoginViewModel model);

        Task LogoutAsync();

        Task<string?> GenerateResetTokenAsync(
            string email);

        Task<IdentityResult> ResetPasswordAsync(
            ResetPasswordViewModel model);
    }
}
