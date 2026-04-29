namespace AttendanceManagementSystemAPI.Models.Entities;

public class User
{
    public int Id { get; set; }
    public string UserCode { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Status { get; set; } = "Active";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public StudentProfile? StudentProfile { get; set; }
    public InstructorProfile? InstructorProfile { get; set; }

    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public ICollection<AttendanceSession> CreatedAttendanceSessions { get; set; } = new List<AttendanceSession>();
    public ICollection<AttendanceRecord> RecordedAttendanceRecords { get; set; } = new List<AttendanceRecord>();
    public ICollection<ExcuseRequest> ReviewedExcuseRequests { get; set; } = new List<ExcuseRequest>();
}
