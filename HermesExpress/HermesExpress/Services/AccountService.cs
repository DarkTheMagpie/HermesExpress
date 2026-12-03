
using HermesExpress.Models;
using HermesExpress.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace HermesExpress.Services
{
    public class AccountService : IAccountService
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;

        public AccountService(
            UserManager<User> userManager,
            SignInManager<User> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<IdentityResult> RegisterAsync(
            RegisterViewModel model)
        {
            var user = new User
            {
                FirstName = model.FirstName.Trim(),
                LastName = model.LastName.Trim(),
                UserName = model.Email.Trim(),
                Email = model.Email.Trim(),
                PhoneNumber = model.PhoneNumber,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            var result = await _userManager.CreateAsync(
                user, model.Password);

            if (result.Succeeded)
            {
                var roleResult = await _userManager
                    .AddToRoleAsync(user, "Customer");

                if (!roleResult.Succeeded)
                {
                    await _userManager.DeleteAsync(user);
                    return roleResult;
                }

                await _signInManager.SignInAsync(
                    user, isPersistent: false);
            }

            return result;
        }

        public async Task<SignInResult> LoginAsync(
            LoginViewModel model)
        {
            var user = await _userManager
                .FindByEmailAsync(model.Email.Trim());

            if (user == null || !user.IsActive)
            {
                return SignInResult.Failed;
            }

            return await _signInManager.PasswordSignInAsync(
                user,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: true);
        }

        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
        }

        public async Task<string?> GenerateResetTokenAsync(
            string email)
        {
            var user = await _userManager.FindByEmailAsync(email);

            if (user == null || !user.IsActive)
            {
                return null;
            }

            return await _userManager
                .GeneratePasswordResetTokenAsync(user);
        }

        public async Task<IdentityResult> ResetPasswordAsync(
            ResetPasswordViewModel model)
        {
            var user = await _userManager
                .FindByEmailAsync(model.Email);

            if (user == null || !user.IsActive)
            {
                return IdentityResult.Failed(
                    new IdentityError
                    {
                        Description = "Не удалось восстановить пароль"
                    });
            }

            return await _userManager.ResetPasswordAsync(
                user,
                model.Token,
                model.Password);
        }
    }
}
