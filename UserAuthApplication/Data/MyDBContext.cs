using Microsoft.EntityFrameworkCore;
using UserAuthApplication.Entity;

namespace UserAuthApplication.Data
{
    public class MyDBContext: DbContext
    {
        public MyDBContext(DbContextOptions<MyDBContext> options) : base(options) { }
        public DbSet<User> Users { get; set; }
    }
}
