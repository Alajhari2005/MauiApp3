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
            return await _con.students
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<Student>> GetStudentByDepartment(string dep)
        {
            return await _con.students.AsNoTracking()
                .Where(s => s.Department == dep).
                OrderByDescending(s=>s.Grade).ToListAsync();
        }
        public async Task<List<Student>> GetTopPerformers(int count = 3)
        {
            return await _con.students.AsNoTracking()
                .OrderByDescending(s => s.Grade).Take(count).ToListAsync();
        }
       public async Task<List<Student>> getHighestGrade()
        {
            if (!await _con.students.AnyAsync())
                return new List<Student>();

            double maxG = await _con.students.AsNoTracking()
                .MaxAsync(s => s.Grade);
            return await _con.students.AsNoTracking()
                .Where(s => s.Grade == maxG).ToListAsync();
        }
        public double SumGrade(List<Student> std)
        {
            if (std == null || !std.Any())
                return 0;
            return std.Sum(s => s.Grade);
        }

       
    }
}
