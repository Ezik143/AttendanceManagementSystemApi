namespace AttendanceManagementSystemAPI.Models.Entities;

public class ExcuseRequest
{
    public int Id { get; set; }
    public int AttendanceRecordId { get; set; }
    public int StudentUserId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string? AttachmentUrl { get; set; }
    public string ReviewStatus { get; set; } = "Pending";
    public int? ReviewedByUserId { get; set; }
    public DateTime? ReviewedAt { get; set; }

    public AttendanceRecord AttendanceRecord { get; set; } = null!;
    public StudentProfile Student { get; set; } = null!;
    public User? ReviewedByUser { get; set; }
}
