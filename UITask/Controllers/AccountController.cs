using Microsoft.AspNetCore.Mvc;
using UI.BDO.Models;
using UI.DAL.Interface;

namespace UITask.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserRepository _userRepository;

        public AccountController(IUserRepository userRepositry)
        {
            _userRepository = userRepositry;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Login(string UserName , string Password)
        {
            UserCreate model = new UserCreate();
            var data = _userRepository.Login(UserName, Password );
            if (data.Success)
            {
                return RedirectToAction("Index", "User");
            }
            ModelState.AddModelError(string.Empty, data.Message);
            return RedirectToAction("Index");
        }


    }
}
