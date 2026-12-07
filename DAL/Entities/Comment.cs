using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Entities
{
    public class Comment
    {
        public int Id { get; set; }

        // Foreign Key
        public int TicketId { get; set; }

        // Navigation Property
        public Ticket Ticket { get; set; } = null!;

        // Foreign Key

        public int CreatedByUserId { get; set; }
        [ForeignKey(nameof(CreatedByUserId))]
        public User CreatedByUser { get; set; }

        [Required]
        [StringLength(2000)]
        public string Content { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
