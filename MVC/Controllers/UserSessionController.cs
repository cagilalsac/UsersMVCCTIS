using APP.Services;
using Microsoft.AspNetCore.Mvc;

namespace MVC.Controllers
{
    public class UserSessionController : Controller
    {
        private readonly UserSessionService _userSessionService;

        public UserSessionController(UserSessionService userSessionService)
        {
            _userSessionService = userSessionService;
        }

        public IActionResult Index() => View(_userSessionService.Get());
        
        public IActionResult Add(int userId)
        {
            _userSessionService.Add(userId);
            return RedirectToAction("Index", "Users");
        }

        public IActionResult Remove(int userId)
        {
            _userSessionService.Remove(userId);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Clear()
        {
            _userSessionService.Clear();
            return RedirectToAction(nameof(Index));
        }
    }
}
