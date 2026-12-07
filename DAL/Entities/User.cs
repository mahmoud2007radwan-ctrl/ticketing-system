using System.ComponentModel.DataAnnotations;

using Shared.Enums;


namespace DAL.Entities
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(255)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string Passowrd { get; set; } = string.Empty;

        [Required]
        public UserRole Role { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.Now;


        public ICollection<Comment> TicketsComment { get; } = new List<Comment>();

        public ICollection<Ticket> CreatedTickets { get; } = new List<Ticket>();
        public ICollection<Ticket> AssignedTickets { get; } = new List<Ticket>();

    }
}