using System;
using System.Collections.Generic;
using System.Text;
using MauiApp3.Models;
namespace MauiApp3.Services
{
    public interface IStudent
    {
        Task AddStudent(Student std);
        Task<List<Student>> GetStudentByDepartment(int depID);
        Task<List<Student>> GetTopPerformers(int count = 3);
        Task<List<Student>> getHighestGrade();
        public double SumGrade(List<Student> std);
        Task<List<Student>> GetAllStudents();
        Task<List<Department>> GetDepartmentsAsync();
        Task<bool> AddDepartmentAsync(Department dept);
    }
}
