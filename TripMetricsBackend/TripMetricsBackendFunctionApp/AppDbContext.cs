using Microsoft.EntityFrameworkCore;
using TripMetricsBackendFunctionApp.Models;

namespace TripMetricsBackendFunctionApp
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Friendship> Friendships { get; set; }
        public DbSet<FriendshipRequest> FriendshipRequests { get; set; }
        public DbSet<Achievement> Achievements { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<UserAchievement> UserAchievements { get; set; }
        public DbSet<DriverLogbook> DriverLogbooks { get; set; }
        public DbSet<GPSPosition> GPSPositions { get; set; }
        public DbSet<RecurringAchievement> RecurringAchievements { get; set; }
        public DbSet<DriverStatistics> DriverStatistics { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // UserAchievement composite key
            modelBuilder.Entity<UserAchievement>()
                .HasKey(ua => new { ua.U_Id, ua.A_Id });

            modelBuilder.Entity<UserAchievement>()
                .Property(ua => ua.U_Id)
                .HasMaxLength(128)
                .IsRequired();

            modelBuilder.Entity<UserAchievement>()
                .HasOne(ua => ua.User)
                .WithMany(u => u.UserAchievements)
                .HasForeignKey(ua => ua.U_Id);

            modelBuilder.Entity<UserAchievement>()
                .HasOne(ua => ua.Achievement)
                .WithMany(a => a.UserAchievements)
                .HasForeignKey(ua => ua.A_Id);

            // DriverLogbook primary key and relationships
            modelBuilder.Entity<DriverLogbook>()
                .HasKey(d => d.DL_Id);

            modelBuilder.Entity<DriverLogbook>()
                .Property(d => d.U_Id)
                .HasMaxLength(128)
                .IsRequired();

            modelBuilder.Entity<DriverLogbook>()
                .HasOne(d => d.User)
                .WithMany(u => u.DriverLogbooks)
                .HasForeignKey(d => d.U_Id);

            modelBuilder.Entity<DriverLogbook>()
                .Property(d => d.TopSpeedKmH)
                .HasPrecision(8, 2);

            // GPSPosition primary key and relationships
            modelBuilder.Entity<GPSPosition>()
                .HasKey(g => g.G_Id);

            modelBuilder.Entity<GPSPosition>()
                .HasOne(g => g.DriverLogbook)
                .WithMany(d => d.GPSPositions)
                .HasForeignKey(g => g.DL_Id);

            modelBuilder.Entity<GPSPosition>()
                .Property(g => g.Date_Time)
                .HasColumnType("datetime2(3)");

            // Achievement primary key and relationships
            modelBuilder.Entity<Achievement>()
                .HasKey(a => a.A_Id);

            modelBuilder.Entity<Achievement>()
                .HasOne(a => a.Category)
                .WithMany(c => c.Achievements)
                .HasForeignKey(a => a.Category_Id)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Achievement>()
                .Property(a => a.A_Id)
                .ValueGeneratedOnAdd();

            // Category primary key
            modelBuilder.Entity<Category>()
                .HasKey(c => c.C_Id);

            modelBuilder.Entity<Category>()
                .Property(c => c.C_Id)
                .ValueGeneratedOnAdd();

            // Friendship composite key and relationships
            modelBuilder.Entity<Friendship>()
                .HasKey(f => new { f.User1_Id, f.User2_Id });

            modelBuilder.Entity<Friendship>()
                .Property(f => f.User1_Id)
                .HasMaxLength(128)
                .IsRequired();

            modelBuilder.Entity<Friendship>()
                .Property(f => f.User2_Id)
                .HasMaxLength(128)
                .IsRequired();

            modelBuilder.Entity<Friendship>()
                .HasOne(f => f.User1)
                .WithMany(u => u.FriendshipsAsUser1)
                .HasForeignKey(f => f.User1_Id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Friendship>()
                .HasOne(f => f.User2)
                .WithMany(u => u.FriendshipsAsUser2)
                .HasForeignKey(f => f.User2_Id)
                .OnDelete(DeleteBehavior.Restrict);

            // FriendshipRequest primary key and relationships
            modelBuilder.Entity<FriendshipRequest>()
                .HasKey(fr => fr.Id);

            modelBuilder.Entity<FriendshipRequest>()
                .Property(fr => fr.RequesterId)
                .HasMaxLength(128)
                .IsRequired();

            modelBuilder.Entity<FriendshipRequest>()
                .Property(fr => fr.ReceiverId)
                .HasMaxLength(128)
                .IsRequired();

            // Optionally, add relationships if you want navigation properties in FriendshipRequest:
            // modelBuilder.Entity<FriendshipRequest>()
            //     .HasOne<User>()
            //     .WithMany()
            //     .HasForeignKey(fr => fr.RequesterId)
            //     .OnDelete(DeleteBehavior.Restrict);
            // modelBuilder.Entity<FriendshipRequest>()
            //     .HasOne<User>()
            //     .WithMany()
            //     .HasForeignKey(fr => fr.ReceiverId)
            //     .OnDelete(DeleteBehavior.Restrict);

            // User primary key
            modelBuilder.Entity<User>()
                .HasKey(u => u.U_Id);

            modelBuilder.Entity<User>()
                .Property(u => u.U_Id)
                .HasMaxLength(128)
                .IsRequired();

            // RecurringAchievement primary key and relationships
            modelBuilder.Entity<RecurringAchievement>()
                .HasKey(r => r.RA_Id);

            modelBuilder.Entity<RecurringAchievement>()
                .HasOne(r => r.Achievement)
                .WithMany()
                .HasForeignKey(r => r.Achievement_Id)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<RecurringAchievement>()
                .Property(r => r.RA_Id)
                .ValueGeneratedOnAdd();

            // DriverStatistics primary key and relationships
            modelBuilder.Entity<DriverStatistics>()
                .HasKey(ds => ds.U_Id);

            modelBuilder.Entity<DriverStatistics>()
                .HasOne(ds => ds.User)
                .WithMany()
                .HasForeignKey(ds => ds.U_Id);
        }
    }
}