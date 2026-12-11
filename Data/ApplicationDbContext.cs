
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
    }
}
