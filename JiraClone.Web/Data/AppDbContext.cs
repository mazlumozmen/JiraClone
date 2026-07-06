using Microsoft.EntityFrameworkCore;
using JiraClone.Web.Models;
using System.Collections.Generic;

namespace JiraClone.Web.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Project> Projects => Set<Project>();
    public DbSet<Issue> Issues => Set<Issue>();
}