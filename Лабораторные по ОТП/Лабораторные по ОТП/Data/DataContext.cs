using Microsoft.EntityFrameworkCore;
using Лабораторные_по_ОТП.Models;

namespace Лабораторные_по_ОТП.Data
{
    public class DataContext : DbContext
    {
        public DbSet<Bus> Buses { get; set; }
        public DbSet<Route> Routes { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Waybill> Waybills { get; set; }
        public DbSet<BusRouteAssignment> BusRouteAssignments { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=otp_lab2;Username=postgres;Password=123456789");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Waybill>()
                .HasOne<Bus>().WithMany().HasForeignKey(w => w.BusId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Waybill>()
                .HasOne<Route>().WithMany().HasForeignKey(w => w.RouteId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Waybill>()
                .HasOne<Employee>().WithMany().HasForeignKey(w => w.DriverId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<BusRouteAssignment>()
                .HasOne<Bus>().WithMany().HasForeignKey(a => a.BusId).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<BusRouteAssignment>()
                .HasOne<Route>().WithMany().HasForeignKey(a => a.RouteId).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<BusRouteAssignment>()
                .HasIndex(a => new { a.BusId, a.RouteId }).IsUnique();

            modelBuilder.Entity<Employee>()
                .Property(e => e.Role).HasConversion<string>();

            modelBuilder.Entity<Waybill>()
                .Property(w => w.Shift).HasConversion<int>();
            modelBuilder.Entity<Waybill>()
    .Property(w => w.Date)
    .HasColumnType("timestamp without time zone");
        }
    }
}