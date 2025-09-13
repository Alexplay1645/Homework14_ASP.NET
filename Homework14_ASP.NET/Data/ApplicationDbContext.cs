using Homework14_ASP.NET.Models;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Homework14_ASP.NET.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<TaskItem> Tasks { get; set; }
    }
}
