
namespace Shared.Models
{
    public class TicketListViewModel
    {
        public TicketEditViewModel Ticket { get; set; }

        public string CreatedByName { get; set; }
            = string.Empty;

        public string AssignedToName { get; set; }
            = string.Empty;
    }
}