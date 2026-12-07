using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Spotly.Models
{
    public class BookingContext : IdentityDbContext<ApplicationUser>
    {
        public BookingContext(DbContextOptions<BookingContext> options): base(options) {}

        public DbSet<Resource> Resources { get; set; }
        public DbSet<Booking> Bookings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Store enums as readable text in SQL ("Room", "Pending", ...)
            modelBuilder.Entity<Resource>()
                .Property(r => r.Category)
                .HasConversion<string>()
                .HasMaxLength(20);

            modelBuilder.Entity<Resource>()
                .HasIndex(r => r.Code)
                .IsUnique();

            modelBuilder.Entity<Booking>()
                .Property(b => b.Status)
                .HasConversion<string>()
                .HasMaxLength(20);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Resource)
                .WithMany()
                .HasForeignKey(b => b.ResourceId)
                .OnDelete(DeleteBehavior.Restrict); // can't delete a resource that has bookings

            // Speeds up the conflict check (same resource, overlapping times)
            modelBuilder.Entity<Booking>()
                .HasIndex(b => new { b.ResourceId, b.Start, b.End });

            modelBuilder.Entity<Booking>()
                .ToTable(t => t.HasCheckConstraint("CK_Booking_EndAfterStart", "[End] > [Start]"));

            modelBuilder.Entity<Booking>()
                .Ignore(b => b.BlocksSlot);

            SeedData(modelBuilder);
        }

        private static void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Resource>().HasData(
                new Resource { ResourceId = 1, Name = "Computer Lab", Code = "A101", Category = ResourceCategory.Lab, Location = "Building A, 1st floor", Capacity = 30, IsActive = true },
                new Resource { ResourceId = 2, Name = "Mathematics Room", Code = "A102", Category = ResourceCategory.Room, Location = "Building A, 1st floor", Capacity = 35, IsActive = true },
                new Resource { ResourceId = 3, Name = "Study Room 1", Code = "B201", Category = ResourceCategory.Room, Location = "Library, 2nd floor", Capacity = 6, IsActive = true },
                new Resource { ResourceId = 4, Name = "Study Room 2", Code = "B202", Category = ResourceCategory.Room, Location = "Library, 2nd floor", Capacity = 6, IsActive = true },
                new Resource { ResourceId = 5, Name = "Chemistry Lab", Code = "C110", Category = ResourceCategory.Lab, Location = "Building C, 1st floor", Capacity = 24, IsActive = true },
                new Resource { ResourceId = 6, Name = "Media Lab", Code = "C210", Category = ResourceCategory.Lab, Location = "Building C, 2nd floor", Capacity = 16, IsActive = true },
                new Resource { ResourceId = 7, Name = "Projector Epson", Code = "PRJ-01", Category = ResourceCategory.Equipment, Location = "IT desk", IsActive = true },
                new Resource { ResourceId = 8, Name = "Projector BenQ", Code = "PRJ-02", Category = ResourceCategory.Equipment, Location = "IT desk", IsActive = true },
                new Resource { ResourceId = 9, Name = "Laptop Dell Latitude", Code = "LAP-01", Category = ResourceCategory.Equipment, Location = "IT desk", IsActive = true },
                new Resource { ResourceId = 10, Name = "Laptop MacBook Air", Code = "LAP-02", Category = ResourceCategory.Equipment, Location = "IT desk", IsActive = true },
                new Resource { ResourceId = 11, Name = "Camera Canon EOS", Code = "CAM-01", Category = ResourceCategory.Equipment, Location = "Media Lab", IsActive = true },
                new Resource { ResourceId = 12, Name = "Conference Room", Code = "D300", Category = ResourceCategory.Room, Location = "Building D, 3rd floor", Capacity = 12, IsActive = false },
                                new Resource { ResourceId = 13, Name = "Physics Lab", Code = "C120", Category = ResourceCategory.Lab, Location = "Building C, 1st floor", Capacity = 24, IsActive = true },
                new Resource { ResourceId = 14, Name = "Biology Lab", Code = "C130", Category = ResourceCategory.Lab, Location = "Building C, 1st floor", Capacity = 24, IsActive = true },
                new Resource { ResourceId = 15, Name = "Networking Lab", Code = "A201", Category = ResourceCategory.Lab, Location = "Building A, 2nd floor", Capacity = 20, IsActive = true },
                new Resource { ResourceId = 16, Name = "Study Room 3", Code = "B203", Category = ResourceCategory.Room, Location = "Library, 2nd floor", Capacity = 4, IsActive = true },
                new Resource { ResourceId = 17, Name = "Seminar Room", Code = "D210", Category = ResourceCategory.Room, Location = "Building D, 2nd floor", Capacity = 40, IsActive = true },
                new Resource { ResourceId = 18, Name = "Lecture Hall", Code = "E100", Category = ResourceCategory.Room, Location = "Building E, ground floor", Capacity = 120, IsActive = true },
                new Resource { ResourceId = 19, Name = "Podcast Studio", Code = "C220", Category = ResourceCategory.Room, Location = "Building C, 2nd floor", Capacity = 4, IsActive = true },
                new Resource { ResourceId = 20, Name = "Document Camera", Code = "DOC-01", Category = ResourceCategory.Equipment, Location = "IT desk", IsActive = true },
                new Resource { ResourceId = 21, Name = "Microphone Kit", Code = "MIC-01", Category = ResourceCategory.Equipment, Location = "Media Lab", IsActive = true },
                new Resource { ResourceId = 22, Name = "VR Headset Meta Quest", Code = "VR-01", Category = ResourceCategory.Equipment, Location = "IT desk", IsActive = true }
            );

            var created = new DateTime(2026, 12, 1, 9, 0, 0);

            modelBuilder.Entity<Booking>().HasData(
                new Booking { BookingId = 1, UserId = "member-1", ResourceId = 1, Start = new DateTime(2026, 12, 7, 9, 0, 0), End = new DateTime(2026, 12, 7, 11, 0, 0), Status = BookingStatus.Approved, CreatedAt = created },
                new Booking { BookingId = 2, UserId = "member-2", ResourceId = 1, Start = new DateTime(2026, 12, 7, 13, 0, 0), End = new DateTime(2026, 12, 7, 15, 0, 0), Status = BookingStatus.Pending, CreatedAt = created },
                new Booking { BookingId = 3, UserId = "member-1", ResourceId = 3, Start = new DateTime(2026, 12, 8, 10, 0, 0), End = new DateTime(2026, 12, 8, 12, 0, 0), Status = BookingStatus.Approved, CreatedAt = created },
                new Booking { BookingId = 4, UserId = "member-3", ResourceId = 7, Start = new DateTime(2026, 12, 8, 14, 0, 0), End = new DateTime(2026, 12, 8, 16, 0, 0), Status = BookingStatus.Pending, CreatedAt = created },
                new Booking { BookingId = 5, UserId = "member-2", ResourceId = 5, Start = new DateTime(2026, 12, 9, 9, 0, 0), End = new DateTime(2026, 12, 9, 12, 0, 0), Status = BookingStatus.Approved, CreatedAt = created },
                new Booking { BookingId = 6, UserId = "member-3", ResourceId = 9, Start = new DateTime(2026, 12, 9, 13, 0, 0), End = new DateTime(2026, 12, 9, 17, 0, 0), Status = BookingStatus.Rejected, CreatedAt = created },
                new Booking { BookingId = 7, UserId = "member-1", ResourceId = 11, Start = new DateTime(2026, 12, 10, 10, 0, 0), End = new DateTime(2026, 12, 10, 12, 0, 0), Status = BookingStatus.Pending, CreatedAt = created },
                new Booking { BookingId = 8, UserId = "member-2", ResourceId = 6, Start = new DateTime(2026, 12, 10, 13, 0, 0), End = new DateTime(2026, 12, 10, 15, 0, 0), Status = BookingStatus.Cancelled, CreatedAt = created },
                new Booking { BookingId = 9, UserId = "member-3", ResourceId = 2, Start = new DateTime(2026, 12, 11, 9, 0, 0), End = new DateTime(2026, 12, 11, 10, 30, 0), Status = BookingStatus.Approved, CreatedAt = created },
                new Booking { BookingId = 10, UserId = "member-1", ResourceId = 8, Start = new DateTime(2026, 12, 11, 13, 0, 0), End = new DateTime(2026, 12, 11, 15, 0, 0), Status = BookingStatus.Pending, CreatedAt = created }
            );
        }
    }
}
