namespace AttendanceManagementSystemAPI.Models.Entities;

public class Term
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public bool IsActive { get; set; }

    public ICollection<ClassOffering> Classes { get; set; } = new List<ClassOffering>();
}
