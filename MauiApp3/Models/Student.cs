using MauiApp3.Models;
using System.ComponentModel.DataAnnotations;

namespace MauiApp3.Models;

public class Student
{
    [Key]
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public string ClassRoom { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string AcademicYear { get; set; } = string.Empty;
    public double Grade { get; set; }


}