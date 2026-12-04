using Microsoft.EntityFrameworkCore;

namespace Spotly.Models
{
    public class BookingContext:DbContext
    {
        public BookingContext(DbContextOptions<BookingContext> options): base(options) {}

        DbSet<Booking> Bookings { get; set; }
        DbSet<Classroom> Classroom { get; set; }
        DbSet<Student> Students { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Booking>()
                .HasKey(b => b.BookingId);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Student)
                .WithMany()
                .HasForeignKey(b => b.StudentId);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Classroom)
                .WithMany()
                .HasForeignKey(b => b.ClassroomId);

            modelBuilder.Entity<Booking>().HasData(
                new Booking {
                    BookingId = 1,
                    StudentId = 1,
                    ClassroomId = 1,
                    Equipment = null,
                    BookedDate = new DateTime(2026, 12, 4, 14, 30, 0)
                });

            modelBuilder.Entity<Student>().HasData(
                new Student
                {
                    StudentId = 1,
                    StudentFirstName = "John",
                    StudentLastName = "Smith"
                },
                new Student
                {
                    StudentId = 2,
                    StudentFirstName = "Emma",
                    StudentLastName = "Brown"
                });

            modelBuilder.Entity<Classroom>().HasData(
                new Classroom
                {
                    ClassroomId = 1,
                    ClassroomName = "Computer Lab",
                    ClassroomNumber = "A101",
                    ClassroomType = "Laboratory"
                },
                new Classroom
                {
                    ClassroomId = 2,
                    ClassroomName = "Mathematics Room",
                    ClassroomNumber = "A102",
                    ClassroomType = "Lecture"
                });
        }
    }
}
