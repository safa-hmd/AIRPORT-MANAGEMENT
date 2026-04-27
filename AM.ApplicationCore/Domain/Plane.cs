using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AM.ApplicationCore.Domain
{
    public enum PlaneType { Boing,Aurbus}
    public class Plane

    {
        public int capacity { get; set; }
        public DateTime ManufactureDate { get; set; }

        public int PlanedId{ get; set; }


        public  PlaneType PlaneType{ get; set; }

        public ICollection<Flight> Flights { get; set;}

        public override string? ToString()
        {
            return "PlaneType = " + this.PlaneType +" ,Capacity:" + this.capacity + " ,ManufactureDate : " + this.ManufactureDate ;
        }

        //public Plane(int capacity, DateTime manufactureDate, PlaneType planeType)
        //{
        //    this.capacity = capacity;
        //    ManufactureDate = manufactureDate;
        //    PlaneType = planeType;
        //}
    }
}
