using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AM.ApplicationCore.Domain
{
    public static class PassengerExtension
    {
        public static string UpperFullName(this Passenger p)
        {
            string firstName = char.ToUpper(p.FirstName[0]) + p.FirstName.Substring(1);
            string lastName = char.ToUpper(p.LastName[0]) + p.LastName.Substring(1);
            return $"{firstName} {lastName}";
        }
    }
}
