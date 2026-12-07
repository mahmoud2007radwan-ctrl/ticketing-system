namespace Application.Services.Comment
{
    public interface ICommentService
    {
        List<Shared.Models.CommentEditViewModel> GetAll();
        Shared.Models.CommentEditViewModel? GetById(int id);
        List<Shared.Models.TicketEditViewModel> GetAvailableTickets();
        List<Shared.Models.UserEditViewModel> GetActiveUsers();
        bool Create(Shared.Models.CommentEditViewModel model, int authorId);
        bool Update(Shared.Models.CommentEditViewModel model);
        bool Delete(int id);
        int GetCount(int ticketId);
    }
}
