using MauiApp3.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MauiApp3.Models;

public class Student
{
    [Key]
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public string ClassRoom { get; set; } = string.Empty;
    //public string Department { get; set; } = string.Empty;
    public string AcademicYear { get; set; } = string.Empty;
    public double Grade { get; set; }
    public int DepaId { set; get; }

    [ForeignKey(nameof(DepaId))]
    public Department? department { set; get; }
   


}