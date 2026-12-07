using System.ComponentModel.DataAnnotations;

using Shared.Enums;
using Shared.Models.SharedModel;


namespace Shared.Models
{
    public class TicketCreateViewModel
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(2000)]
        public string Description { get; set; } = string.Empty;

        public TicketPriority Priority { get; set; }

        public int? AssignedToUserId { get; set; }

        public List<DDLModel> Users { get; set; }
            = new List<DDLModel>();
    }
}