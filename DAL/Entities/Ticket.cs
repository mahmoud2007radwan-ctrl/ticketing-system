using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Shared.Enums;


namespace DAL.Entities
{
    public class Ticket
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(2000)]
        public string Description { get; set; } = string.Empty;

        public TicketPriority Priority { get; set; }

        public TicketStatus Status { get; set; }


       

        public DateTime CreatedDate { get; set; }

        public DateTime? UpdatedDate { get; set; }


        // Navigation Properties
        public int CreatedByUserId { get; set; }
        [ForeignKey("CreatedByUserId")]///select * from users where id= AssignedToUserId
        public User CreatedByUser { get; set; }

        public int AssignedToUserId { get; set; }

        [ForeignKey("AssignedToUserId")]/// select * from users where id = AssignedToUserId
        public User? AssignedToUser { get; set; }


        public ICollection<Comment> Comments { get; } = new List<Comment>();

    }
}