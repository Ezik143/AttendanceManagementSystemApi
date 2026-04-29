namespace AttendanceManagementSystemAPI.Models.Entities;

public class ClassOffering
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public int TermId { get; set; }
    public int InstructorUserId { get; set; }
    public string Section { get; set; } = string.Empty;
    public string? Room { get; set; }
    public string? DeliveryMode { get; set; }

    public Course Course { get; set; } = null!;
    public Term Term { get; set; } = null!;
    public InstructorProfile Instructor { get; set; } = null!;
    public ICollection<ClassSchedule> ClassSchedules { get; set; } = new List<ClassSchedule>();
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    public ICollection<AttendanceSession> AttendanceSessions { get; set; } = new List<AttendanceSession>();
}
