using MauiApp3.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace MauiApp3.Services
{
    public class StudentService : IStudent
    {
        private readonly DBCon _con;

        public StudentService(DBCon conn)
        {
            _con = conn;
        }

        public async Task AddStudent(Student std)
        {
            await _con.students.AddAsync(std);
            await _con.SaveChangesAsync();
        }

        public async Task<List<Student>> GetAllStudents()
        {
            return await _con.students.Include(s=>s.department)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<Student>> GetStudentByDepartment(int depId)
        {
            return await _con.students.Include(s=> s.department).
                AsNoTracking()
                .Where(s => s.DepaId == depId).
                OrderByDescending(s=>s.Grade).ToListAsync();
        }
        public async Task<List<Student>> GetTopPerformers(int count = 3)
        {
            return await _con.students.Include(s=>s.department).AsNoTracking()
                .OrderByDescending(s => s.Grade).Take(count).ToListAsync();
        }
       public async Task<List<Student>> getHighestGrade()
        {
            if (!await _con.students.AnyAsync())
                return new List<Student>();

            double maxG = await _con.students.AsNoTracking()
                .MaxAsync(s => s.Grade);
            return await _con.students.Include(a=>a.department).AsNoTracking()
                .Where(s => s.Grade == maxG).ToListAsync();
        }
        public double SumGrade(List<Student> std)
        {
            if (std == null || !std.Any())
                return 0;
            return std.Sum(s => s.Grade);
        }

       public async Task<List<Department>> GetDepartmentsAsync()
        {
            return await _con.departments.AsNoTracking()
                .OrderBy(d => d.Name).ToListAsync();
        }

        public async Task<bool> AddDepartmentAsync(Department dept)
        {
            string cleanName = dept.Name.Trim();
            bool exists = await _con.departments.AnyAsync(d => d.Name == cleanName);
            if (exists)
                return false;

            dept.Name = cleanName;
            await _con.departments.AddAsync(dept);
            await _con.SaveChangesAsync();
            return true;
        }
    }
}
