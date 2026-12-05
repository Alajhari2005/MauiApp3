using MauiApp3.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace MauiApp3.Services
{
    public class DBCon : DbContext
    {
        public DbSet<Student> students { get; set; }
        public DbSet<Department> departments { set; get; }
        public DBCon()
        {
            //Database.EnsureDeleted();
            Database.EnsureCreated();
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            String dbPath = Path.Combine(FileSystem.AppDataDirectory, "College.db");
            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }

        
        
    }
}
