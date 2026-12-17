using Gym.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Gym.Contexts;

public class GymDbContext : DbContext
{
    //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    //{
    //    optionsBuilder.UseSqlServer("Default");
    //}

    public GymDbContext(DbContextOptions<GymDbContext> optons) : base(optons)
    {
        
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GymDbContext).Assembly);
    }

    #region DbSets

    public DbSet<Member> Members { get; set; }
    public DbSet<Trainer> Trainers { get; set; }
    public DbSet<Plan> Plans { get; set; }
    public DbSet<Session> Sessions { get; set; }
    public DbSet<MemberPlan> Memberships { get; set; }


    #endregion
}
