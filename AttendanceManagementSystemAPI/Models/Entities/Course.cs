namespace AttendanceManagementSystemAPI.Models.Entities;

public class Course
{
    public int Id { get; set; }
    public int DepartmentId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int Units { get; set; }

    public Department Department { get; set; } = null!;
    public ICollection<ClassOffering> Classes { get; set; } = new List<ClassOffering>();
}
