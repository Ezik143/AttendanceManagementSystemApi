using AttendanceManagementSystemAPI.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace AttendanceManagementSystemAPI.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<StudentProfile> StudentProfiles => Set<StudentProfile>();
    public DbSet<InstructorProfile> InstructorProfiles => Set<InstructorProfile>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Term> Terms => Set<Term>();
    public DbSet<ClassOffering> Classes => Set<ClassOffering>();
    public DbSet<ClassSchedule> ClassSchedules => Set<ClassSchedule>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<AttendanceSession> AttendanceSessions => Set<AttendanceSession>();
    public DbSet<AttendanceRecord> AttendanceRecords => Set<AttendanceRecord>();
    public DbSet<ExcuseRequest> ExcuseRequests => Set<ExcuseRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(x => x.UserCode).IsUnique();
            entity.HasIndex(x => x.Email).IsUnique();
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.HasKey(x => new { x.UserId, x.RoleId });

            entity.HasOne(x => x.User)
                .WithMany(x => x.UserRoles)
                .HasForeignKey(x => x.UserId);

            entity.HasOne(x => x.Role)
                .WithMany(x => x.UserRoles)
                .HasForeignKey(x => x.RoleId);
        });

        modelBuilder.Entity<StudentProfile>(entity =>
        {
            entity.HasKey(x => x.UserId);
            entity.HasIndex(x => x.StudentNo).IsUnique();

            entity.HasOne(x => x.User)
                .WithOne(x => x.StudentProfile)
                .HasForeignKey<StudentProfile>(x => x.UserId);

            entity.HasOne(x => x.Department)
                .WithMany(x => x.StudentProfiles)
                .HasForeignKey(x => x.DepartmentId);
        });

        modelBuilder.Entity<InstructorProfile>(entity =>
        {
            entity.HasKey(x => x.UserId);
            entity.HasIndex(x => x.EmployeeNo).IsUnique();

            entity.HasOne(x => x.User)
                .WithOne(x => x.InstructorProfile)
                .HasForeignKey<InstructorProfile>(x => x.UserId);

            entity.HasOne(x => x.Department)
                .WithMany(x => x.InstructorProfiles)
                .HasForeignKey(x => x.DepartmentId);
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasIndex(x => x.Code).IsUnique();
        });

        modelBuilder.Entity<Course>(entity =>
        {
            entity.HasIndex(x => x.Code).IsUnique();

            entity.HasOne(x => x.Department)
                .WithMany(x => x.Courses)
                .HasForeignKey(x => x.DepartmentId);
        });

        modelBuilder.Entity<Term>(entity =>
        {
            entity.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<ClassOffering>(entity =>
        {
            entity.HasOne(x => x.Course)
                .WithMany(x => x.Classes)
                .HasForeignKey(x => x.CourseId);

            entity.HasOne(x => x.Term)
                .WithMany(x => x.Classes)
                .HasForeignKey(x => x.TermId);

            entity.HasOne(x => x.Instructor)
                .WithMany(x => x.Classes)
                .HasForeignKey(x => x.InstructorUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ClassSchedule>(entity =>
        {
            entity.HasOne(x => x.Class)
                .WithMany(x => x.ClassSchedules)
                .HasForeignKey(x => x.ClassId);
        });

        modelBuilder.Entity<Enrollment>(entity =>
        {
            entity.HasIndex(x => new { x.ClassId, x.StudentUserId }).IsUnique();

            entity.HasOne(x => x.Class)
                .WithMany(x => x.Enrollments)
                .HasForeignKey(x => x.ClassId);

            entity.HasOne(x => x.Student)
                .WithMany(x => x.Enrollments)
                .HasForeignKey(x => x.StudentUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AttendanceSession>(entity =>
        {
            entity.HasIndex(x => new { x.ClassId, x.SessionDate });

            entity.HasOne(x => x.Class)
                .WithMany(x => x.AttendanceSessions)
                .HasForeignKey(x => x.ClassId);

            entity.HasOne(x => x.Schedule)
                .WithMany(x => x.AttendanceSessions)
                .HasForeignKey(x => x.ScheduleId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(x => x.CreatedByUser)
                .WithMany(x => x.CreatedAttendanceSessions)
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AttendanceRecord>(entity =>
        {
            entity.HasIndex(x => new { x.SessionId, x.StudentUserId }).IsUnique();

            entity.HasOne(x => x.Session)
                .WithMany(x => x.AttendanceRecords)
                .HasForeignKey(x => x.SessionId);

            entity.HasOne(x => x.Student)
                .WithMany(x => x.AttendanceRecords)
                .HasForeignKey(x => x.StudentUserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.RecordedByUser)
                .WithMany(x => x.RecordedAttendanceRecords)
                .HasForeignKey(x => x.RecordedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ExcuseRequest>(entity =>
        {
            entity.HasIndex(x => x.AttendanceRecordId).IsUnique();

            entity.HasOne(x => x.AttendanceRecord)
                .WithOne(x => x.ExcuseRequest)
                .HasForeignKey<ExcuseRequest>(x => x.AttendanceRecordId);

            entity.HasOne(x => x.Student)
                .WithMany(x => x.ExcuseRequests)
                .HasForeignKey(x => x.StudentUserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.ReviewedByUser)
                .WithMany(x => x.ReviewedExcuseRequests)
                .HasForeignKey(x => x.ReviewedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
