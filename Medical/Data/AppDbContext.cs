using Medical.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Medical.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Specialty> Specialties => Set<Specialty>();
    public DbSet<DoctorProfile> DoctorProfiles => Set<DoctorProfile>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<Help> Helps => Set<Help>();
    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Specialty>()
            .HasIndex(s => s.Slug)
            .IsUnique();

        modelBuilder.Entity<DoctorProfile>()
            .Property(d => d.Fee)
            .HasPrecision(10, 2);

        // Navigation (Patient) diye bola, tai extra PatientId1 column toiri hobe na
        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Patient)
            .WithMany()
            .HasForeignKey(a => a.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        // Ek doctor-er ek slot-e shudhu ekjon (Cancelled chara) booking korte parbe
        modelBuilder.Entity<Appointment>()
            .HasIndex(a => new { a.DoctorProfileId, a.ScheduledAtUtc })
            .IsUnique()
            .HasFilter("[ScheduledAtUtc] IS NOT NULL AND [Status] <> 3");

        modelBuilder.Entity<ChatMessage>(e =>
        {
            e.HasKey(x => x.Id);
            e.ToTable("ChatMessages");
            e.Property(x => x.SenderId).HasMaxLength(450).IsRequired();
            e.Property(x => x.ReceiverId).HasMaxLength(450).IsRequired();
            e.Property(x => x.Text).HasMaxLength(1000).IsRequired();
            e.HasIndex(x => new { x.SenderId, x.ReceiverId, x.SentAtUtc });
        });
    }
}