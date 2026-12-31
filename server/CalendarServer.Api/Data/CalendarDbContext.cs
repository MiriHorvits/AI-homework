using CalendarServer.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace CalendarServer.Api.Data;

public class CalendarDbContext(DbContextOptions<CalendarDbContext> options) : DbContext(options)
{
    public DbSet<CalendarEvent> Events => Set<CalendarEvent>();
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<ReminderState> ReminderStates => Set<ReminderState>();
    public DbSet<UserSettings> UserSettings => Set<UserSettings>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CalendarEvent>(e =>
        {
            e.ToTable("Events");
            e.Property(x => x.Title).HasMaxLength(200).IsRequired();
            e.Property(x => x.Description).HasMaxLength(2000);
            e.Property(x => x.ImageFileName).HasMaxLength(260);
            e.HasIndex(x => x.EventDate);
        });

        modelBuilder.Entity<TaskItem>(t =>
        {
            t.ToTable("Tasks");
            t.Property(x => x.Title).HasMaxLength(200).IsRequired();
            t.Property(x => x.Description).HasMaxLength(2000);
            t.HasIndex(x => x.DueDate);
        });

        modelBuilder.Entity<ReminderState>(r =>
        {
            r.ToTable("ReminderStates");
            r.Property(x => x.ReminderKey).HasMaxLength(200).IsRequired();
            r.HasIndex(x => new { x.Kind, x.ReminderKey }).IsUnique();
        });

        modelBuilder.Entity<UserSettings>(s =>
        {
            s.ToTable("UserSettings");
            s.Property(x => x.City).HasMaxLength(100).IsRequired();
            s.Property(x => x.PersonalCandleReminder).HasMaxLength(500);
        });
    }
}
