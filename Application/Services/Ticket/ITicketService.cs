using Shared.Models;


namespace Application.Services.Ticket
{
    public interface ITicketService
    {
        TicketIndexViewModel GetAllTickets(int userId, string? role);
        TicketEditViewModel? GetTicketDetails(int id);
        bool Delete(int id);
        bool Update(TicketEditViewModel model, string? role);
        bool Create(TicketCreateViewModel model, int userId);
    }
}
