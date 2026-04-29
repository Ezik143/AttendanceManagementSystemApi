namespace AttendanceManagementSystemAPI.Models.Entities;

public class StudentProfile
{
    public int UserId { get; set; }
    public string StudentNo { get; set; } = string.Empty;
    public int DepartmentId { get; set; }
    public int YearLevel { get; set; }
    public string? Section { get; set; }

    public User User { get; set; } = null!;
    public Department Department { get; set; } = null!;
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    public ICollection<AttendanceRecord> AttendanceRecords { get; set; } = new List<AttendanceRecord>();
    public ICollection<ExcuseRequest> ExcuseRequests { get; set; } = new List<ExcuseRequest>();
}
