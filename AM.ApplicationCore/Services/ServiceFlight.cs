using AM.ApplicationCore.Domain;
using AM.ApplicationCore.Interfaces;
using System.Diagnostics.CodeAnalysis;

namespace AM.ApplicationCore.Services
{
    public class ServiceFlight : IServiceFlight
    {
        public List<Flight> Flights { get; set; } = new List<Flight>();

        public List<DateTime> GetFlightDates(string destination)
        {
            //List<DateTime> resultat = new List<DateTime>();
            //for (int i = 0; i < Flights.Count; i++)
            //{
            //    if (Flights[i].Destination == destination)
            //        resultat.Add(Flights[i].FlightDate);
            //}
            //return resultat;


            // Version LINQ :
            var sql1 = from flight in Flights
                       where flight.Destination == destination
                       select flight.FlightDate;

            var sql2 = Flights.Where(f => f.Destination == destination)
                          .Select(f => f.FlightDate);

            return sql1.ToList();

        }

        // affiche les vols selon le filtre
        public void GetFlights(string filterType, string filterValue)
        {
            switch (filterType)
            {
                case "Destination":
                    foreach (Flight f in Flights)
                        if (f.Destination.Equals(filterValue))
                            Console.WriteLine(f);
                    break;
                case "FlightDate":
                    foreach (Flight f in Flights)
                        if (f.FlightDate == DateTime.Parse(filterValue))
                            Console.WriteLine(f);
                    break;
                case "EffectiveArrival":
                    foreach (Flight f in Flights)
                        if (f.EffectiveArrival == DateTime.Parse(filterValue))
                            Console.WriteLine(f);
                    break;
                default:
                    Console.WriteLine("invalid Flight Type");
                    break;
            }


        }

        public void ShowFlightDetails(Plane plane)
        {
            var req = from f in Flights
                      where f.Plane == plane
                      select new { f.FlightDate, f.Destination };

            var req1=Flights.Where(f=>f.Plane==plane).Select(f=>new {f.FlightDate,f.Destination });

            foreach (var f in req)
                Console.WriteLine("Date: " + f.FlightDate + " | Destination: " + f.Destination);

        }

        public int ProgrammedFlightNumber(DateTime startDate)
        {
           int  n = 0;
            var req = from f in Flights
                      where DateTime.Compare(f.FlightDate, startDate) > 0 && (f.FlightDate-startDate).TotalDays >=7
                      select f;

            var req1 = Flights.Where(f => (DateTime.Compare(f.FlightDate, startDate)) > 0 && (f.FlightDate - startDate).TotalDays >= 7);
          
            return req.Count();
        }


        public double DurationAverage(string destination)
        {
            var req = from f in Flights
                      where f.Destination.Equals(destination)
                      select f.EstimatedDuration;
            var req1 = Flights.Where(f => f.Destination.Equals(destination))
                              .Select(f => f.EstimatedDuration);

            return req.Average();
        }

        
        public IEnumerable<Flight> OrderedDurationFlights()
        {
            var req = from f in Flights
                      orderby f.EstimatedDuration descending
                      select f;
            var req1 = Flights.OrderByDescending(f => f.EstimatedDuration);

            return req;
        }

        
        public List<Traveller> SeniorTravellers(Flight flight)
        {
            var req = (from p in flight.passengers
                       where p is Traveller
                       orderby ((Traveller)p).BirthDate
                       select (Traveller)p).Take(3);
            var req1 = flight.passengers.OfType<Traveller>()
                                        .OrderBy(t => t.BirthDate)
                                        .Take(3);

            return req.ToList();
        }

       
        public IEnumerable<IGrouping<string, Flight>> DestinationGroupedFlights()
        {
            var req = from f in Flights
                      group f by f.Destination;
            var req1 = Flights.GroupBy(f => f.Destination);

            foreach (var g in req)
            {
                Console.WriteLine("Destination: " + g.Key);
                foreach (var f in g)
                    Console.WriteLine("  Décollage: " + f.FlightDate);
            }

            return req;
        }
    }