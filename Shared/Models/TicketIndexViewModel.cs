

namespace Shared.Models
{
    public class TicketIndexViewModel
    {
        public List<TicketEditViewModel> Tickets { get; set; }
            = new List<TicketEditViewModel>();

        public List<UserEditViewModel> Users { get; set; }
            = new List<UserEditViewModel>();
    }
}