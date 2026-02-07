using Microsoft.AspNetCore.Mvc;
using DemoNetCoreMVC.Models;

namespace DemoNetCoreMVC.Controllers
{
    public class RegisterController : Controller
    {
        // GET: /Register
        public IActionResult Index()
        {
            return View();
        }

        // POST: /Register
        [HttpPost]
        public IActionResult Index(User user)
        {
            if (ModelState.IsValid)
            {
                // Đăng ký thành công (giả lập)
                return View("Success", user);
            }

            // Nếu sai -> trả lại form + hiện lỗi
            return View(user);
        }
    }
}
