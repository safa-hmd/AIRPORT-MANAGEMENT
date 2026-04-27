using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AM.infrastructure
{
    internal class AMContext : DbContext
    {


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            optionsBuilder.UseSqlServer(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=airportmangerDB;Integrated Security=True;");
            base.OnConfiguring(optionsBuilder);

        }

        public DbSet<Plane> planes { get; set; }
        public DbSet<Flight> Flights { get; set; }
        public DbSet<Passenger>passengers { get; set; }
        public DbSet<Staff> staff { get; set; }
        public DbSet<Traveller> travellers { get; set; }

    }
}
