using Application.Services.Comment;

using Microsoft.AspNetCore.Mvc;

using Shared.Models;

namespace TicketingSystem.Controllers
{
    public class CommentController : Controller
    {
        private readonly ICommentService _commentService;

        public CommentController(ICommentService commentService)
        {
            _commentService = commentService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(_commentService.GetAll());
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var comment = _commentService.GetById(id);
            return comment == null ? NotFound() : View(comment);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var userId = GetCurrentUserId();

            if (!userId.HasValue)
            {
                return RedirectToAction("Index", "Login");
            }

            var model = new CommentEditViewModel { UserId = userId.Value };
            PopulateOptions(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CommentEditViewModel model)
        {
            var userId = GetCurrentUserId();

            if (!userId.HasValue)
            {
                return RedirectToAction("Index", "Login");
            }

            model.UserId = userId.Value;

            if (!ModelState.IsValid)
            {
                PopulateOptions(model);
                return View(model);
            }

            if (!_commentService.Create(model, userId.Value))
            {
                ModelState.AddModelError(string.Empty, "The comment could not be created. Verify the ticket and try again.");
                PopulateOptions(model);
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var model = _commentService.GetById(id);

            if (model == null)
            {
                return NotFound();
            }

            PopulateOptions(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(CommentEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                PopulateOptions(model);
                return View(model);
            }

            if (!_commentService.Update(model))
            {
                ModelState.AddModelError(string.Empty, "The comment could not be updated. Verify the ticket and try again.");
                PopulateOptions(model);
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var comment = _commentService.GetById(id);
            return comment == null ? NotFound() : View(comment);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            if (!_commentService.Delete(id))
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult GetCommentsCount(int ticketId)
        {
            //return Json(_commentService.GetCount(ticketId));
            var count = _commentService.GetCount(ticketId);
            return Json(count);

        }

        private int? GetCurrentUserId()
        {
            return HttpContext.Session.GetInt32("UserId");
        }

        private void PopulateOptions(CommentEditViewModel model)
        {
            model.Tickets = _commentService.GetAvailableTickets();
            model.Users = _commentService.GetActiveUsers();
        }
    }
}
