using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MauiApp3.Models
{
    public class Department
    {
        [Key]
        public int DepaId { get; set; }
        public string Name { set; get; } = string.Empty;

        public ICollection<Student> students { set; get; } = new List<Student>();

    }
}
