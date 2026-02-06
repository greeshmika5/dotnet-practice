using Microsoft.EntityFrameworkCore;
using DotnetPractice.Models;

namespace DotnetPractice.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    
    public DbSet<Event> Events { get; set; }
}