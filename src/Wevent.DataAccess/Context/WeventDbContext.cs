using Wevent.DataAccess.Configurations;
using Wevent.DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace Wevent.DataAccess.Context;

public class WeventDbContext : DbContext
{
    public virtual DbSet<UserDb> Users { get; set; }
    public virtual DbSet<EventDb> Events { get; set; }
    public virtual DbSet<NotificationDb> Notifications { get; set; }
    public virtual DbSet<ParticipationDb> Participations { get; set; }

    public WeventDbContext(DbContextOptions<WeventDbContext> options)
        : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new EventConfiguration());
        modelBuilder.ApplyConfiguration(new UserConfiguration());
        modelBuilder.ApplyConfiguration(new NotificationConfiguration());
        modelBuilder.ApplyConfiguration(new ParticipationConfiguration());
    }
}
