using Microsoft.EntityFrameworkCore;
namespace TrainingCenter.Api;
public class TrainingCenterDbContext(DbContextOptions<TrainingCenterDbContext> options):DbContext(options) {
public DbSet<Student> Students => Set<Student>();
public DbSet<Instructor> Instructors => Set<Instructor>();
public DbSet<Course> Courses => Set<Course>();
public DbSet<Enrollment> Enrollments => Set<Enrollment>();
public DbSet<User> Users => Set<User>();
protected override void OnModelCreating(ModelBuilder m) {
 m.Entity<User>().HasIndex(x=>x.Email).IsUnique();
 m.Entity<Course>().HasOne<Instructor>().WithMany().HasForeignKey(x=>x.InstructorId).OnDelete(DeleteBehavior.Restrict);
 m.Entity<Enrollment>().HasOne<Student>().WithMany().HasForeignKey(x=>x.StudentId).OnDelete(DeleteBehavior.Restrict);
 m.Entity<Enrollment>().HasOne<Course>().WithMany().HasForeignKey(x=>x.CourseId).OnDelete(DeleteBehavior.Restrict);
}
}
