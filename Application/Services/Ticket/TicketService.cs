using DAL.DB;

using Microsoft.EntityFrameworkCore;

using Shared.Enums;
using Shared.Models;

using TicketEntity = DAL.Entities.Ticket;

namespace Application.Services.Ticket
{
    public class TicketService : ITicketService
    {
        private readonly ApplicationDbContext _context;

        public TicketService(ApplicationDbContext context)
        {
            _context = context;
        }

        public TicketIndexViewModel GetAllTickets(int userId, string? role)
        {
            var query = _context.Tickets
                .AsNoTracking()
                .Include(t => t.CreatedByUser)
                .Include(t => t.AssignedToUser)
                .AsQueryable();

            if (role != UserRole.Admin.ToString())
            {
                query = query.Where(t => t.CreatedByUserId == userId);
            }

            var tickets = query
                .OrderByDescending(t => t.CreatedDate)
                .ToList();

            return new TicketIndexViewModel
            {
                Tickets = tickets.Select(MapTicket).ToList(),
                Users = _context.Users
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
                    .ToList()
            };
        }

        public TicketEditViewModel? GetTicketDetails(int id)
        {
            var ticket = _context.Tickets
                .AsNoTracking()
                .Include(t => t.CreatedByUser)
                .Include(t => t.AssignedToUser)
                .Include(t => t.Comments)
                    .ThenInclude(c => c.CreatedByUser)
                .FirstOrDefault(t => t.Id == id);

            if (ticket == null)
            {
                return null;
            }

            var model = MapTicket(ticket);
            model.Comments = ticket.Comments
                .OrderBy(c => c.CreatedDate)
                .Select(c => new CommentViewModel
                {
                    Content = c.Content
                })
                .ToList();

            return model;
        }

        public bool Create(TicketCreateViewModel model, int userId)
        {
            if (!model.AssignedToUserId.HasValue ||
                !_context.Users.Any(u => u.Id == model.AssignedToUserId.Value && u.IsActive))
            {
                return false;
            }

            var ticket = new TicketEntity
            {
                Title = model.Title.Trim(),
                Description = model.Description.Trim(),
                Priority = model.Priority,
                CreatedByUserId = userId,
                AssignedToUserId = model.AssignedToUserId.Value,
                Status = TicketStatus.Open,
                CreatedDate = DateTime.Now
            };

            _context.Tickets.Add(ticket);
            _context.SaveChanges();

            return true;
        }

        public bool Update(TicketEditViewModel model, string? role)
        {
            if (!model.Id.HasValue ||
                !model.AssignedToUserId.HasValue ||
                string.IsNullOrWhiteSpace(model.Title) ||
                string.IsNullOrWhiteSpace(model.Description))
            {
                return false;
            }

            var ticket = _context.Tickets.FirstOrDefault(t => t.Id == model.Id.Value);

            if (ticket == null ||
                !_context.Users.Any(u => u.Id == model.AssignedToUserId.Value && u.IsActive))
            {
                return false;
            }

            if (ticket.Status != model.Status &&
                model.Status == TicketStatus.InProgress &&
                role != UserRole.Developer.ToString())
            {
                return false;
            }

            ticket.Title = model.Title.Trim();
            ticket.Description = model.Description.Trim();
            ticket.Priority = model.Priority;
            ticket.Status = model.Status;
            ticket.AssignedToUserId = model.AssignedToUserId.Value;
            ticket.UpdatedDate = DateTime.Now;

            _context.SaveChanges();

            return true;
        }

        public bool Delete(int id)
        {
            var ticket = _context.Tickets.FirstOrDefault(t => t.Id == id);

            if (ticket == null)
            {
                return false;
            }

            _context.Tickets.Remove(ticket);
            _context.SaveChanges();

            return true;
        }

        private static TicketEditViewModel MapTicket(TicketEntity ticket)
        {
            return new TicketEditViewModel
            {
                Id = ticket.Id,
                Title = ticket.Title,
                Description = ticket.Description,
                Priority = ticket.Priority,
                Status = ticket.Status,
                CreatedByUserId = ticket.CreatedByUserId,
                AssignedToUserId = ticket.AssignedToUserId,
                CreatedDate = ticket.CreatedDate,
                UpdatedDate = ticket.UpdatedDate
            };
        }
    }
}
