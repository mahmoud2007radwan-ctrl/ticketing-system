using Application.Services.Users;

using Microsoft.AspNetCore.Mvc;

using Shared.Models;

namespace TicketingSystem.Controllers
{
    public class UserController : Controller
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            if (!IsAdmin())
            {
                // Forbid 
                return Forbid();
            }

            return View(_userService.GetAll());
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            if (!IsAdmin())
            {
                return Forbid();
            }

            var user = _userService.GetById(id);
            return user == null ? NotFound() : View(user);
        }

        [HttpGet]
        public IActionResult Create()
        {
            if (!IsAdmin())
            {
                return Forbid();
            }

            return View(new UserCreateViewModel { IsActive = true });
        }

        [HttpPost]
        //[ValidateAntiForgeryToken]
        public IActionResult Create(UserCreateViewModel model)
        {
            if (!IsAdmin())
            {
                return Forbid();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (!_userService.Create(model))
            {
                ModelState.AddModelError(nameof(model.Email), "This email is already registered.");
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (!IsAdmin())
            {
                return Forbid();
            }

            var user = _userService.GetById(id);
            return user == null ? NotFound() : View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, UserEditViewModel model)
        {
            if (!IsAdmin())
            {
                return Forbid();
            }

            if (id != model.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (!_userService.Update(model))
            {
                ModelState.AddModelError(nameof(model.Email), "The user could not be updated. The email may already be registered.");
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            if (!IsAdmin())
            {
                return Forbid();
            }

            var user = _userService.GetById(id);
            return user == null ? NotFound() : View(user);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            if (!IsAdmin())
            {
                return Forbid();
            }

            if (!_userService.Deactivate(id))
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("Role") == "Admin";
        }
    }
}
