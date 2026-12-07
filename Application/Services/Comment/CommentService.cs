using DAL.DB;
using DAL.Entities;
using CommentEntity = DAL.Entities.Comment;

using Microsoft.EntityFrameworkCore;

using Shared.Models;

namespace Application.Services.Comment
{
    public class CommentService : ICommentService
    {
        private readonly ApplicationDbContext _context;

        public CommentService(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<CommentEditViewModel> GetAll()
        {
            var comments = _context.Comments
                .AsNoTracking()
                .Include(c => c.Ticket)
                .Include(c => c.CreatedByUser)
                .OrderByDescending(c => c.CreatedDate)
                .ToList();

            return comments.Select(Map).ToList();
        }

        public CommentEditViewModel? GetById(int id)
        {
            var comment = _context.Comments
                .AsNoTracking()
                .Include(c => c.Ticket)
                .Include(c => c.CreatedByUser)
                .FirstOrDefault(c => c.Id == id);

            return comment == null ? null : Map(comment);
        }

        public List<TicketEditViewModel> GetAvailableTickets()
        {
            return _context.Tickets
                .AsNoTracking()
                .OrderByDescending(t => t.CreatedDate)
                .Select(t => new TicketEditViewModel
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    Priority = t.Priority,
                    Status = t.Status,
                    CreatedByUserId = t.CreatedByUserId,
                    AssignedToUserId = t.AssignedToUserId,
                    CreatedDate = t.CreatedDate,
                    UpdatedDate = t.UpdatedDate
                })
                .ToList();
        }

        public List<UserEditViewModel> GetActiveUsers()
        {
            return _context.Users
                .AsNoTracking()
                .Where(u => u.IsActive)
                .OrderBy(u => u.FullName)
                .Select(u => new UserEditViewModel
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    Email = u.Email,
                    Role = u.Role,
                    IsActive = u.IsActive,
                    CreatedDate = u.CreatedDate
                })
                .ToList();
        }

        public bool Create(CommentEditViewModel model, int authorId)
        {
            if (model.TicketId <= 0 || string.IsNullOrWhiteSpace(model.Content))
            {
                return false;
            }

            var ticketExists = _context.Tickets.Any(t => t.Id == model.TicketId);
            var authorIsActive = _context.Users.Any(u => u.Id == authorId && u.IsActive);

            if (!ticketExists || !authorIsActive)
            {
                return false;
            }

            var comment = new CommentEntity
            {
                TicketId = model.TicketId,
                CreatedByUserId = authorId,
                Content = model.Content.Trim(),
                CreatedDate = DateTime.Now
            };

            _context.Comments.Add(comment);
            _context.SaveChanges();

            return true;
        }

        public bool Update(CommentEditViewModel model)
        {
            if (model.Id <= 0 || model.TicketId <= 0 || string.IsNullOrWhiteSpace(model.Content))
            {
                return false;
            }

            var comment = _context.Comments.FirstOrDefault(c => c.Id == model.Id);
            var ticketExists = _context.Tickets.Any(t => t.Id == model.TicketId);

            if (comment == null || !ticketExists)
            {
                return false;
            }

            comment.TicketId = model.TicketId;
            comment.Content = model.Content.Trim();
            _context.SaveChanges();

            return true;
        }

        public bool Delete(int id)
        {
            var comment = _context.Comments.FirstOrDefault(c => c.Id == id);

            if (comment == null)
            {
                return false;
            }

            _context.Comments.Remove(comment);
            _context.SaveChanges();

            return true;
        }

        public int GetCount(int ticketId)
        {
            return _context.Comments.Count(c => c.TicketId == ticketId);
        }

        private static CommentEditViewModel Map(CommentEntity comment)
        {
            var item = new CommentEditViewModel
            {
                Id = comment.Id,
                TicketId = comment.TicketId,
                UserId = comment.CreatedByUserId,
                Content = comment.Content,
                CreatedDate = comment.CreatedDate,
                TicketTitle = comment.Ticket?.Title ?? "Unknown Ticket",
                UserName = comment.CreatedByUser?.FullName ?? "Unknown User"
            };

            item.Comment = new CommentEditViewModel
            {
                Id = item.Id,
                TicketId = item.TicketId,
                UserId = item.UserId,
                Content = item.Content,
                CreatedDate = item.CreatedDate
            };

            return item;
        }
    }
}
