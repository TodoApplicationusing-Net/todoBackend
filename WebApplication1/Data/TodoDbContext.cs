using Microsoft.EntityFrameworkCore;
using WebApplication1.Models.Domain;

namespace WebApplication1.Data
{
    public class TodoDbContext : DbContext
    {
        public TodoDbContext(DbContextOptions dbContextOptions): base(dbContextOptions) { }

       public DbSet<TodoItem> TodoItems { get; set; }
    }
}
