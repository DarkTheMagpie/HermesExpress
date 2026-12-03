
using HermesExpress.Services;
using HermesExpress.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HermesExpress.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAccountService _accountService;
        private readonly EmailService _emailService;
        private readonly ILogger<AccountController> _logger;
        private readonly IConfiguration _configuration;

        public AccountController(
            IAccountService accountService,
            EmailService emailService,
            ILogger<AccountController> logger,
            IConfiguration configuration)
        {
            _accountService = accountService;
            _emailService = emailService;
            _logger = logger;
            _configuration = configuration;
        }

        // Страница регистрации
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register()
        {
            return View();
        }

        // Регистрация пользователя
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(
            RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _accountService.RegisterAsync(model);

            if (result.Succeeded)
            {
                return RedirectToAction("Index", "Home");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(
                    string.Empty, error.Description);
            }

            return View(model);
        }

        // Страница входа
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

        // Вход в аккаунт
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _accountService.LoginAsync(model);

            if (result.Succeeded)
            {
                return RedirectToAction("Index", "Home");
            }

            if (result.IsLockedOut)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Аккаунт временно заблокирован. Попробуйте позже.");
            }
            else
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Неверная электронная почта или пароль");
            }

            return View(model);
        }

        // Выход из аккаунта
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _accountService.LogoutAsync();

            return RedirectToAction("Index", "Home");
        }

        // Страница восстановления пароля
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        // Создание токена и отправка письма
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(
            ForgotPasswordViewModel model)
        {
            Console.WriteLine(
                "[HERMES MAIL] Получен запрос восстановления.");

            if (!ModelState.IsValid)
            {
                Console.WriteLine(
                    "[HERMES MAIL] Ошибка проверки формы.");

                return View(model);
            }

            Console.WriteLine(
                "[HERMES MAIL] Форма успешно проверена.");

            try
            {
                var token = await _accountService
                    .GenerateResetTokenAsync(model.Email);

                if (string.IsNullOrEmpty(token))
                {
                    Console.WriteLine(
                        "[HERMES MAIL] Токен не создан.");

                    return View("ForgotPasswordConfirmation");
                }

                Console.WriteLine(
                    "[HERMES MAIL] Токен успешно создан.");

                var baseUrl =
                    _configuration["AppSettings:BaseUrl"];

                if (string.IsNullOrWhiteSpace(baseUrl))
                {
                    Console.WriteLine(
                        "[HERMES MAIL] ОШИБКА: не настроен BaseUrl.");

                    return View("ForgotPasswordConfirmation");
                }

                Console.WriteLine(
                    "[HERMES MAIL] BaseUrl найден.");

                var resetPath = Url.Action(
                    nameof(ResetPassword),
                    "Account",
                    new
                    {
                        email = model.Email,
                        token = token
                    });

                if (string.IsNullOrEmpty(resetPath))
                {
                    Console.WriteLine(
                        "[HERMES MAIL] Не удалось создать ссылку.");

                    return View("ForgotPasswordConfirmation");
                }

                var resetLink =
                    baseUrl.TrimEnd('/') + resetPath;

                Console.WriteLine(
                    "[HERMES MAIL] Ссылка восстановления создана.");

                var emailBody =
                    EmailTemplates.ResetPassword(resetLink);

                Console.WriteLine(
                    "[HERMES MAIL] Шаблон письма создан.");

                Console.WriteLine(
                    "[HERMES MAIL] Начинаем отправку письма...");

                await _emailService.SendEmailAsync(
                    model.Email,
                    "Восстановление пароля — HermesExpress",
                    emailBody);

                Console.WriteLine(
                    "[HERMES MAIL] Письмо успешно отправлено!");

                _logger.LogInformation(
                    "Письмо восстановления пароля отправлено.");
            }
            catch (System.Net.Mail.SmtpException ex)
            {
                Console.WriteLine(
                    "[HERMES MAIL] ОШИБКА SMTP!");

                Console.WriteLine(
                    $"[HERMES MAIL] Код ошибки: {ex.StatusCode}");

                _logger.LogError(
                    "Ошибка SMTP при отправке письма: {StatusCode}",
                    ex.StatusCode);
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "[HERMES MAIL] ПРОИЗОШЛА ОШИБКА!");

                Console.WriteLine(
                    $"[HERMES MAIL] Тип ошибки: {ex.GetType().Name}");

                _logger.LogError(
                    "Ошибка восстановления пароля: {ErrorType}",
                    ex.GetType().Name);
            }

            return View("ForgotPasswordConfirmation");
        }

        // Страница нового пароля
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResetPassword(
            string email, string token)
        {
            if (string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(token))
            {
                return BadRequest();
            }

            return View(new ResetPasswordViewModel
            {
                Email = email,
                Token = token
            });
        }

        // Сохранение нового пароля
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(
            ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _accountService
                .ResetPasswordAsync(model);

            if (result.Succeeded)
            {
                return RedirectToAction(nameof(Login));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(
                    string.Empty, error.Description);
            }

            return View(model);
        }

        // Страница отказа в доступе
        [HttpGet]
        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
