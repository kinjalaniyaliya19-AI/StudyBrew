using Microsoft.EntityFrameworkCore;
using StudyBrew.Models;

namespace StudyBrew.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<StudyRoom> StudyRooms { get; set; }
        public DbSet<RoomMember> RoomMembers { get; set; }
        public DbSet<FocusSession> FocusSessions { get; set; }
        public DbSet<ChatMessage> ChatMessages { get; set; }
        public DbSet<StudyGoal> StudyGoals { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // StudyRoom → HostUser (Restrict)
            modelBuilder.Entity<StudyRoom>()
                .HasOne(r => r.HostUser)
                .WithMany()
                .HasForeignKey(r => r.HostUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // RoomMember → User (Restrict)
            modelBuilder.Entity<RoomMember>()
                .HasOne(rm => rm.User)
                .WithMany()
                .HasForeignKey(rm => rm.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // RoomMember → StudyRoom (OK to Cascade)
            modelBuilder.Entity<RoomMember>()
                .HasOne(rm => rm.Room)
                .WithMany(r => r.RoomMembers)
                .HasForeignKey(rm => rm.RoomId)
                .OnDelete(DeleteBehavior.Cascade);

            // FocusSession → User (Restrict)
            modelBuilder.Entity<FocusSession>()
                .HasOne(fs => fs.User)
                .WithMany()
                .HasForeignKey(fs => fs.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // FocusSession → StudyRoom (Restrict to be safe)
            modelBuilder.Entity<FocusSession>()
                .HasOne(fs => fs.Room)
                .WithMany()
                .HasForeignKey(fs => fs.RoomId)
                .OnDelete(DeleteBehavior.Restrict);
        }



    }
}
