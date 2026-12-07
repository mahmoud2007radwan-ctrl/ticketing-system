using Application.Services.Comment;
using Application.Services.Ticket;
using Application.Services.Users;

using Microsoft.AspNetCore.Mvc;

using Shared.Models;
using Shared.Models.SharedModel;

namespace TicketingSystem.Controllers
{
    public class TicketController : Controller
    {
        private readonly ITicketService _ticketService;
        private readonly IUserService _userService;
        private readonly ICommentService _commentService;

        public TicketController(
            ITicketService ticketService,
            IUserService userService,
            ICommentService commentService)
        {
            _ticketService = ticketService;
            _userService = userService;
            _commentService = commentService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult GetTicketList()
        {
            var userId = GetCurrentUserId();

            var model = _ticketService.GetAllTickets(userId.Value, HttpContext.Session.GetString("Role"));
            return PartialView("_TicketsList", model);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var model = _ticketService.GetTicketDetails(id);

            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var userId = GetCurrentUserId();
            return View(new TicketCreateViewModel { Users = LoadUsers(userId.Value) });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(TicketCreateViewModel model)
        {
            var userId = GetCurrentUserId();

            if (!userId.HasValue)
            {
                return RedirectToAction("Index", "Login");
            }

            if (!ModelState.IsValid)
            {
                model.Users = LoadUsers(userId.Value);
                return View(model);
            }

            if (!_ticketService.Create(model, userId.Value))
            {
                ModelState.AddModelError(string.Empty, "The ticket could not be created. Verify the assigned user and try again.");
                model.Users = LoadUsers(userId.Value);
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var userId = GetCurrentUserId();

            if (!userId.HasValue)
            {
                return RedirectToAction("Index", "Login");
            }

            var model = _ticketService.GetTicketDetails(id);

            if (model == null)
            {
                return NotFound();
            }

            model.Users = LoadUsers(userId.Value);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, TicketEditViewModel model)
        {
            var userId = GetCurrentUserId();

            if (!userId.HasValue)
            {
                return RedirectToAction("Index", "Login");
            }

            if (!model.Id.HasValue || model.Id.Value != id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                model.Users = LoadUsers(userId.Value);
                return View(model);
            }

            if (!_ticketService.Update(model, HttpContext.Session.GetString("Role")))
            {
                ModelState.AddModelError(string.Empty, "The ticket could not be updated. Verify the assigned user and status change.");
                model.Users = LoadUsers(userId.Value);
                return View(model);
            }

            return RedirectToAction(nameof(Details), new { id = model.Id });
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var ticket = _ticketService.GetTicketDetails(id);

            if (ticket == null)
            {
                return NotFound();
            }

            return View(ticket);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            if (!_ticketService.Delete(id))
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteAjax(int id)
        {
            if (id <= 0)
            {
                return Json(false);
            }

            if (!_ticketService.Delete(id))
            {
                return Json(false);
            }

            return Json(true);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddComment(int ticketId, string content)
        {
            var userId = GetCurrentUserId();

            if (!userId.HasValue)
            {
                return RedirectToAction("Index", "Login");
            }

            var result = _commentService.Create(new CommentEditViewModel
            {
                TicketId = ticketId,
                Content = content
            }, userId.Value);

            if (!result)
            {
                TempData["CommentError"] = "The comment could not be added.";
            }

            return RedirectToAction(nameof(Details), new { id = ticketId });
        }

        private int? GetCurrentUserId()
        {
            return HttpContext.Session.GetInt32("UserId");
        }

        private List<DDLModel> LoadUsers(int currentUserId)
        {
            return _userService.GetAllUsersDDL(currentUserId);
        }
    }
}
