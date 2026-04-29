namespace AttendanceManagementSystemAPI.Models.Entities;

public class AttendanceSession
{
    public int Id { get; set; }
    public int ClassId { get; set; }
    public int? ScheduleId { get; set; }
    public DateOnly SessionDate { get; set; }
    public DateTime OpenedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ClosedAt { get; set; }
    public int CreatedByUserId { get; set; }

    public ClassOffering Class { get; set; } = null!;
    public ClassSchedule? Schedule { get; set; }
    public User CreatedByUser { get; set; } = null!;
    public ICollection<AttendanceRecord> AttendanceRecords { get; set; } = new List<AttendanceRecord>();
}
