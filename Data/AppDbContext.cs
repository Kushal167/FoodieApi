using FoodieApi.Models;
using Microsoft.EntityFrameworkCore;  // lets you talk to the database

namespace FoodieApi.Data;

// connection between c# and database
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();
    modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
}

    public DbSet<User> Users => Set<User>();  // the database has a table called Users and tell to provide that table
}

// without this file you cannot read or erite to the database