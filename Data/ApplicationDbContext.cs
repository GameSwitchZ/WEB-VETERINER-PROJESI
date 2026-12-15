
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikTakip.Models;

namespace VeterinerKlinikTakip.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Clinic> Clinics { get; set; } = null!;

        public DbSet<Owner> Owners { get; set; } = null!;

        public DbSet<Pet> Pets { get; set; } = null!;

        public DbSet<Veterinarian> Veterinarians { get; set; } = null!;

        public DbSet<ClinicService> ClinicServices { get; set; } = null!;

        public DbSet<Appointment> Appointments { get; set; } = null!;

        public DbSet<VaccinationRecord> VaccinationRecords { get; set; } = null!;

        public DbSet<VetNote> VetNotes { get; set; } = null!;


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Bir Owner yalnızca bir Identity kullanıcısına bağlıdır.
            builder.Entity<Owner>()
                .HasOne(owner => owner.IdentityUser)
                .WithOne()
                .HasForeignKey<Owner>(owner => owner.IdentityUserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Aynı Identity kullanıcısı için ikinci Owner oluşturulamaz.
            builder.Entity<Owner>()
                .HasIndex(owner => owner.IdentityUserId)
                .IsUnique();
        }

    }
}
