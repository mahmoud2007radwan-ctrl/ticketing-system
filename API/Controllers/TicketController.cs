using Application.Services.Comment;
using Application.Services.Ticket;
using Application.Services.Users;

using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    public class TicketController : Controller
    {
        #region Private
        private readonly ITicketService _ticketService;
        private readonly IUserService _userService;
        private readonly ICommentService _commentService; 
        #endregion

        #region CTOR
        public TicketController(
    ITicketService ticketService,
    IUserService userService,
    ICommentService commentService)
        {
            _ticketService = ticketService;
            _userService = userService;
            _commentService = commentService;
        } 
        #endregion

        [HttpGet]
        public IActionResult GetTicketList()
        {
            var userId = 1;

            var model = _ticketService.GetAllTickets(userId, HttpContext.Session.GetString("Role"));
            return Json(model);
        }
    }
}
