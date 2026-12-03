using Bajaj.Corporate.Events.Domain;
using Microsoft.EntityFrameworkCore;

namespace Bajaj.Corporate.Events.Dal;

public class DbContext : Microsoft.EntityFrameworkCore.DbContext
{
    public DbContext(DbContextOptions<DbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Organization> Organizations => Set<Organization>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<EventCategory> EventCategories => Set<EventCategory>();
    public DbSet<Venue> Venues => Set<Venue>();
    public DbSet<CorporateEvent> Events => Set<CorporateEvent>();
    public DbSet<EventSession> EventSessions => Set<EventSession>();
    public DbSet<EventFeedback> EventFeedback => Set<EventFeedback>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer("Server=AMRUTHA96535W2\\SQLEXPRESS;Database=BajajEventsDb;Integrated Security=True;TrustServerCertificate=True");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Organization>()
            .HasIndex(organization => organization.Domain)
            .IsUnique()
            .HasFilter("[Domain] IS NOT NULL");
        modelBuilder.Entity<Organization>()
            .Property(organization => organization.CreatedAt)
            .HasDefaultValueSql("SYSUTCDATETIME()");

        modelBuilder.Entity<Department>()
            .HasIndex(department => new { department.OrganizationId, department.Name })
            .IsUnique();
        modelBuilder.Entity<Department>()
            .HasOne(department => department.Organization)
            .WithMany(organization => organization.Departments)
            .HasForeignKey(department => department.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<User>()
            .HasIndex(user => user.Email)
            .IsUnique();
        modelBuilder.Entity<User>()
            .HasOne(user => user.Role)
            .WithMany(role => role.Users)
            .HasForeignKey(user => user.RoleId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Employee>()
            .HasIndex(employee => employee.EmployeeCode)
            .IsUnique();
        modelBuilder.Entity<Employee>()
            .HasIndex(employee => employee.Email)
            .IsUnique();
        modelBuilder.Entity<Employee>()
            .HasOne(employee => employee.Organization)
            .WithMany(organization => organization.Employees)
            .HasForeignKey(employee => employee.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Employee>()
            .HasOne(employee => employee.Department)
            .WithMany(department => department.Employees)
            .HasForeignKey(employee => employee.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Employee>()
            .HasOne(employee => employee.User)
            .WithOne(user => user.Employee)
            .HasForeignKey<Employee>(employee => employee.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<EventCategory>()
            .HasIndex(category => new { category.OrganizationId, category.Name })
            .IsUnique();
        modelBuilder.Entity<EventCategory>()
            .HasOne(category => category.Organization)
            .WithMany(organization => organization.EventCategories)
            .HasForeignKey(category => category.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Venue>()
            .HasIndex(venue => new { venue.OrganizationId, venue.Name })
            .IsUnique();
        modelBuilder.Entity<Venue>()
            .HasOne(venue => venue.Organization)
            .WithMany(organization => organization.Venues)
            .HasForeignKey(venue => venue.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<CorporateEvent>()
            .ToTable("Events", table => table.HasCheckConstraint("CK_Events_DateRange", "[EndDateTime] > [StartDateTime]"));
        modelBuilder.Entity<CorporateEvent>()
            .HasOne(corporateEvent => corporateEvent.Organization)
            .WithMany(organization => organization.Events)
            .HasForeignKey(corporateEvent => corporateEvent.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<CorporateEvent>()
            .HasOne(corporateEvent => corporateEvent.Category)
            .WithMany(category => category.Events)
            .HasForeignKey(corporateEvent => corporateEvent.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<CorporateEvent>()
            .HasOne(corporateEvent => corporateEvent.Venue)
            .WithMany(venue => venue.Events)
            .HasForeignKey(corporateEvent => corporateEvent.VenueId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<CorporateEvent>()
            .HasOne(corporateEvent => corporateEvent.Organizer)
            .WithMany(employee => employee.OrganizedEvents)
            .HasForeignKey(corporateEvent => corporateEvent.OrganizerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<EventSession>()
            .ToTable(table => table.HasCheckConstraint("CK_EventSessions_TimeRange", "[EndTime] > [StartTime]"));
        modelBuilder.Entity<EventSession>()
            .HasOne(session => session.Event)
            .WithMany(corporateEvent => corporateEvent.Sessions)
            .HasForeignKey(session => session.EventId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<EventFeedback>()
            .ToTable(table => table.HasCheckConstraint("CK_EventFeedback_Rating", "[Rating] >= 1 AND [Rating] <= 5"));
        modelBuilder.Entity<EventFeedback>()
            .HasIndex(feedback => new { feedback.EventId, feedback.EmployeeId })
            .IsUnique();
        modelBuilder.Entity<EventFeedback>()
            .Property(feedback => feedback.SubmittedAt)
            .HasDefaultValueSql("SYSUTCDATETIME()");
        modelBuilder.Entity<EventFeedback>()
            .HasOne(feedback => feedback.Event)
            .WithMany(corporateEvent => corporateEvent.Feedback)
            .HasForeignKey(feedback => feedback.EventId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<EventFeedback>()
            .HasOne(feedback => feedback.Employee)
            .WithMany(employee => employee.Feedback)
            .HasForeignKey(feedback => feedback.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
