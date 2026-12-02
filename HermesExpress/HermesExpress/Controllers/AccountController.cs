
using Microsoft.AspNetCore.Mvc;

namespace HermesExpress.Controllers
{
    public class AccountController : Controller
    {
        // Открытие страницы входа
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // Обработка формы входа
        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            ViewBag.Message = "Это демонстрационный вход. Авторизация пока не подключена.";
            return View();
        }

        // Открытие страницы регистрации
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // Обработка формы регистрации
        [HttpPost]
        public IActionResult Register(
            string firstName,
            string lastName,
            string email,
            string phoneNumber,
            string password,
            string confirmPassword)
        {
            ViewBag.Message = "Демонстрационная регистрация завершена! Сохранение аккаунта пока не подключено.";
            return View();
        }
    }
}
