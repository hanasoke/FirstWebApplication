using Microsoft.EntityFrameworkCore;

public class FirstWebApplicationContext(DbContextOptions<FirstWebApplicationContext> options) : DbContext(options)
{
    public DbSet<FirstWebApplication.Model.User> User { get; set; } = default!;
}
