using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace AM.ApplicationCore.Domain
{
    public class Passenger
    {
        public DateTime BirthDate { get; set; }
        public string PassportNumber { get; set; }
        public string EmailAddress { get; set; }
        public string FirstName {  get; set; }
        public string LastName { get; set; }
        public int TelNumber {  get; set; }
        public ICollection<Flight> flights { get; set; }

        public bool CheckProfile(string firstName, string lastName)

        {

            return this.FirstName == firstName && this.LastName == lastName;

        }

        public bool CheckProfile(string firstName, string lastName,string email)

        {

            return this.FirstName == firstName && this.LastName == lastName && this.EmailAddress == email;

        }

        public virtual void PassengerType()
        {
            Console.WriteLine("I'am passenger");
        }


    }
}
