using Microsoft.EntityFrameworkCore;
using MVCProject.Models;

namespace MVCProject.Data;

public class MysqlDbContext : DbContext
{
   public MysqlDbContext(DbContextOptions<MysqlDbContext> options) : base(options)
   {
      
   }
   public DbSet<User> users { get; set; }
    
}