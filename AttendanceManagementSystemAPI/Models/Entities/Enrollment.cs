namespace AttendanceManagementSystemAPI.Models.Entities;

public class Enrollment
{
    public int Id { get; set; }
    public int ClassId { get; set; }
    public int StudentUserId { get; set; }
    public string Status { get; set; } = "Enrolled";
    public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;

    public ClassOffering Class { get; set; } = null!;
    public StudentProfile Student { get; set; } = null!;
}
