using Microsoft.EntityFrameworkCore;

public class WebApp2Context(DbContextOptions<WebApp2Context> options) : DbContext(options)
{
    public DbSet<WebApp2.Models.Employee> Employee { get; set; } = default!;
}
