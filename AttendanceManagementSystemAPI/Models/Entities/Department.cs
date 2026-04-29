namespace AttendanceManagementSystemAPI.Models.Entities;

public class Department
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;

    public ICollection<StudentProfile> StudentProfiles { get; set; } = new List<StudentProfile>();
    public ICollection<InstructorProfile> InstructorProfiles { get; set; } = new List<InstructorProfile>();
    public ICollection<Course> Courses { get; set; } = new List<Course>();
}
