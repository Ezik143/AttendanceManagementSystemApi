namespace AttendanceManagementSystemAPI.Models.Entities;

public class ClassSchedule
{
    public int Id { get; set; }
    public int ClassId { get; set; }
    public string DayOfWeek { get; set; } = string.Empty;
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }

    public ClassOffering Class { get; set; } = null!;
    public ICollection<AttendanceSession> AttendanceSessions { get; set; } = new List<AttendanceSession>();
}
