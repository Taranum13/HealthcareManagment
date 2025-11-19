using Abp.Zero.EntityFrameworkCore;
using HealthcareManagement.Entities;
using HealthcareManagment.Authorization.Roles;
using HealthcareManagment.Authorization.Users;
using HealthcareManagment.MultiTenancy;
using Microsoft.EntityFrameworkCore;

namespace HealthcareManagment.EntityFrameworkCore;

public class HealthcareManagmentDbContext : AbpZeroDbContext<Tenant, Role, User, HealthcareManagmentDbContext>
{
    /* Define a DbSet for each entity of the application */
    public DbSet<Patient> Patients { get; set; }
    public DbSet<Doctor> Doctors { get; set; }
    public DbSet<Room> Rooms { get; set; }
    public DbSet<Bed> Beds { get; set; }
    public DbSet<PatientDoctor> PatientDoctors { get; set; }

    public HealthcareManagmentDbContext(DbContextOptions<HealthcareManagmentDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Patient>()
                .Property(x => x.IsDischarged)
                .HasDefaultValue(false);

        builder.Entity<Bed>()
            .Property(x => x.IsOccupied)
            .HasDefaultValue(false);


    }
}

