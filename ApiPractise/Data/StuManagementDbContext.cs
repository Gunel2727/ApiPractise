using ApiPractise.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiPractise.Data
{
    public class StuManagementDbContext:DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Group> Groups { get; set; }
        public StuManagementDbContext(DbContextOptions<StuManagementDbContext> options) : base(options)
        {
        }
        
    }
}
