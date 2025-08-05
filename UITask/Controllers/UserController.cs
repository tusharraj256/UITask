using Microsoft.AspNetCore.Mvc;
using UI.BDO.Models;
using UI.DAL.Interface;
using UI.DAL.Repository;
using UITask.Models;

namespace UITask.Controllers
{
    public class UserController : Controller
    {
        private readonly IUserRepository _userRepository;

        public UserController(IUserRepository userRepositry)
        {
            _userRepository = userRepositry;
        }
       

        public ActionResult Index()
        {
            var users = _userRepository.GetUsers();
            return View(users);
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(UserCreate model)
         {
            if (ModelState.IsValid)
            {
                if (!_userRepository.IsEmailExists(model.Email))
                {
                    _userRepository.CreateUser(model);
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError("", "Email or Mobile already exists.");
            }
            return View(model);
        }

        public ActionResult update(int UserId)
        {
            var user = _userRepository.GetUsers().Find(x => x.UserId == UserId);
            return View(user);
        }

        [HttpPost]
        public ActionResult update(UserCreate model)
        {
            if (ModelState.IsValid)
            {
                _userRepository.UpdateUser(model);
                return RedirectToAction("Index");
            }
            return View(model);
        }

        public ActionResult Delete(int UserId)
        {
            _userRepository.DeleteUser(UserId);
            return RedirectToAction("Index", new { deleted = true });
        }
        [HttpPost]
        public async Task<IActionResult> UploadFile(IFormFile File)
        {
            if (File != null && File.Length > 0)
            {
                var fileName = Path.GetFileName(File.FileName);
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");             
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await File.CopyToAsync(stream);
                }

                return Json(new { success = true, message = "File uploaded successfully." });
            }

            return Json(new { success = false, message = "No file selected." });
        }
    }
}
