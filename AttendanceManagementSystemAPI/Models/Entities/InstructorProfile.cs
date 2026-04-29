namespace AttendanceManagementSystemAPI.Models.Entities;

public class InstructorProfile
{
    public int UserId { get; set; }
    public string EmployeeNo { get; set; } = string.Empty;
    public int DepartmentId { get; set; }
    public string? Rank { get; set; }

    public User User { get; set; } = null!;
    public Department Department { get; set; } = null!;
    public ICollection<ClassOffering> Classes { get; set; } = new List<ClassOffering>();
}
