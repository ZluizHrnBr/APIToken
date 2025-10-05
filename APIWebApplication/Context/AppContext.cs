using Microsoft.EntityFrameworkCore;

namespace APIWebApplication.Context
{
    public class AppContext : DbContext
    {
        public AppContext(DbContextOptions<AppContext> option) : base(option) 
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
        }
     
    }
}
