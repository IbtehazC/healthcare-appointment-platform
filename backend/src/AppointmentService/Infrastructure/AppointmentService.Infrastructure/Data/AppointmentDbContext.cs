using AppointmentService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AppointmentService.Infrastructure.Data;

/// <summary>
/// Database context for Appointment Service
/// </summary>
public class AppointmentDbContext : DbContext
{
    public AppointmentDbContext(DbContextOptions<AppointmentDbContext> options)
        : base(options)
    {
    }

    public DbSet<Appointment> Appointments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Appointment>(entity =>
        {
            // Table configuration
            entity.ToTable("appointments");

            // Primary key
            entity.HasKey(e => e.Id);

            // Configure Version for optimistic concurrency control using PostgreSQL xmin
            entity.Property(e => e.Version)
                .HasColumnName("xmin")
                .HasColumnType("xid")
                .ValueGeneratedOnAddOrUpdate()
                .IsConcurrencyToken();

            // Property configurations
            entity.Property(e => e.Id)
                .HasColumnName("id")
                .IsRequired();

            entity.Property(e => e.PatientId)
                .HasColumnName("patient_id")
                .IsRequired();

            entity.Property(e => e.DoctorId)
                .HasColumnName("doctor_id")
                .IsRequired();

            entity.Property(e => e.StartTimeUtc)
                .HasColumnName("start_time_utc")
                .IsRequired();

            entity.Property(e => e.EndTimeUtc)
                .HasColumnName("end_time_utc")
                .IsRequired();

            entity.Property(e => e.Status)
                .HasColumnName("status")
                .IsRequired()
                .HasConversion<string>();

            entity.Property(e => e.ReasonForVisit)
                .HasColumnName("reason_for_visit")
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(e => e.Notes)
                .HasColumnName("notes")
                .HasMaxLength(2000);

            entity.Property(e => e.CreatedAt)
                .HasColumnName("created_at")
                .IsRequired();

            entity.Property(e => e.UpdatedAt)
                .HasColumnName("updated_at");

            // Indexes for performance and conflict detection
            entity.HasIndex(e => e.PatientId)
                .HasDatabaseName("ix_appointments_patient_id");

            entity.HasIndex(e => e.DoctorId)
                .HasDatabaseName("ix_appointments_doctor_id");

            entity.HasIndex(e => e.StartTimeUtc)
                .HasDatabaseName("ix_appointments_start_time_utc");

            entity.HasIndex(e => e.Status)
                .HasDatabaseName("ix_appointments_status");

            // Composite index for conflict detection queries
            entity.HasIndex(e => new { e.DoctorId, e.StartTimeUtc, e.EndTimeUtc })
                .HasDatabaseName("ix_appointments_doctor_time_range");
        });
    }
}
