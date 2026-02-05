using Auth_Level1_Basic.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Auth_Level1_Basic.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<User> Users { get; set; }
}
