using System.ComponentModel.DataAnnotations;


namespace Shared.Models
{
    public class CommentEditViewModel
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Ticket")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a ticket.")]
        public int TicketId { get; set; }

        public int UserId { get; set; }

        [Required]
        [StringLength(2000)]
        [Display(Name = "Comment")]
        public string Content { get; set; }

        public DateTime CreatedDate { get; set; }

        public string TicketTitle { get; set; }

        public string UserName { get; set; }

        public List<TicketEditViewModel> Tickets { get; set; } = new List<TicketEditViewModel>();
        public string? NewPassword { get; set; }
        public List<UserEditViewModel> Users { get; set; } = new List<UserEditViewModel>();
        public CommentEditViewModel Comment { get; set; }
    }
}
