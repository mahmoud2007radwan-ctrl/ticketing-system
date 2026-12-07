using System.ComponentModel.DataAnnotations;

using Shared.Enums;
using Shared.Models.SharedModel;


namespace Shared.Models
{
    public class TicketEditViewModel
    {
        public int? Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(2000)]
        public string Description { get; set; } = string.Empty;

        public TicketPriority Priority { get; set; }

        public TicketStatus Status { get; set; }

        [Range(
            1,
            int.MaxValue,
            ErrorMessage = "Please select a creator.")]
        public int CreatedByUserId { get; set; }

        public int? AssignedToUserId { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public List<DDLModel> Users { get; set; }
            = new List<DDLModel>();

        public List<CommentViewModel>? Comments { get; set; }
    }
}