namespace AttendanceManagementSystemAPI.Models.Entities;

public class AttendanceRecord
{
    public int Id { get; set; }
    public int SessionId { get; set; }
    public int StudentUserId { get; set; }
    public string AttendanceStatus { get; set; } = "Absent";
    public DateTime? CheckInTime { get; set; }
    public DateTime? CheckOutTime { get; set; }
    public string? Remarks { get; set; }
    public int RecordedByUserId { get; set; }

    public AttendanceSession Session { get; set; } = null!;
    public StudentProfile Student { get; set; } = null!;
    public User RecordedByUser { get; set; } = null!;
    public ExcuseRequest? ExcuseRequest { get; set; }
}
