using AM.ApplicationCore.Domain;
using AM.Infrastructure.Configurations;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace AM.Infrastructure
{
    public class AMContext: DbContext
    {
        public override DbContextId ContextId => base.ContextId;

        DbSet<Plane> Planes { get; set; }
        DbSet<Flight> Flights { get; set; }
        DbSet<Passenger> Passengers { get; set; }
        DbSet<Staff> Staff { get; set; }
        DbSet<Traveller> Travellers { get; set; }
        DbSet<Ticket> Tickets { get; set; }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            configurationBuilder.Properties<DateTime>()
                .HaveColumnType("datetime2");
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseLazyLoadingProxies().UseSqlServer(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=AirportMgmtDB;Integrated Security=True;");
            base.OnConfiguring(optionsBuilder);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new PlaneConfiguration());
            modelBuilder.ApplyConfiguration(new FlightConfiguration());
            modelBuilder.ApplyConfiguration(new PassangerConfiguration());
            modelBuilder.ApplyConfiguration(new TicketConfiguration());

        }
    



    }
}
