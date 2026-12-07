using DAL.Entities;

using Microsoft.EntityFrameworkCore;

namespace DAL.DB
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        public DbSet<Ticket> Tickets { get; set; }

        public DbSet<Comment> Comments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Ticket → Created By CreatedByUser
            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.CreatedByUser)
                .WithMany(u => u.CreatedTickets)
                .HasForeignKey(t => t.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Ticket → Assigned To CreatedByUser
            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.AssignedToUser)
                .WithMany(u => u.AssignedTickets)
                .HasForeignKey(t => t.AssignedToUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Comment → Ticket
            modelBuilder.Entity<Comment>()
                .HasOne(c => c.Ticket)
                .WithMany(t => t.Comments)
                .HasForeignKey(c => c.TicketId)
                .OnDelete(DeleteBehavior.Cascade);

            //// Comment → CreatedByUser
            //modelBuilder.Entity<Comment>()
            //    .HasOne(c => c.CreatedByUser)
            //    .WithMany(u => u.Comments)
            //    .HasForeignKey(c => c.CreatedByUserId)
            //    .OnDelete(DeleteBehavior.Restrict);




            modelBuilder.Entity<Comment>()
                .HasOne(c => c.CreatedByUser)/// user
                .WithMany(t => t.TicketsComment) /// comments 
                .HasForeignKey(c => c.CreatedByUserId)
                .OnDelete(DeleteBehavior.Cascade);


        }

    }
}