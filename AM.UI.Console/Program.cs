// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

using AM.ApplicationCore.Domain;
using AM.ApplicationCore.Services;

//utilisant le contrecteur par defaut 

//Plane plane1 = new Plane();
//plane1.PlaneType = PlaneType.Aurbus;
//plane1.capacity = 150;
//plane1.ManufactureDate = new DateTime(2015, 10, 5); 

//Console.WriteLine(plane1);

////instancation intuitive 

//Plane plane2 = new Plane
//{
//    PlaneType = PlaneType.Aurbus,
//    capacity=200,
//    ManufactureDate = new DateTime(2015,10,5),
//    PlanedId=1,
//};
//Console.WriteLine(plane2); 

//Plane plane3 = new Plane(150,DateTime.Now,PlaneType.Aurbus);
//Console.WriteLine(plane3);


/*** Partie 3 : Polymorphisme De Surcharge ***/
Console.WriteLine("************************************ Testing Signature Polymorphisme ****************************** ");
Passenger p1 = new Passenger { FirstName = "steave", LastName = "jobs", EmailAddress = "steeve.jobs@gmail.com", BirthDate = new DateTime(1955, 01, 01) };
Console.WriteLine("la méthode Checkpassenger");
Console.WriteLine(p1.CheckProfile("Steave", "Jobs"));
Console.WriteLine(p1.CheckProfile("steave", "jobs", "steeve.jobs@gmail"));


ServiceFlight sf = new ServiceFlight();
sf.Flights = TestData.listFlights;

Console.WriteLine("\n===== Test UpperFullName =====");
Console.WriteLine(TestData.traveller1.UpperFullName()); // Traveller1 Traveller1
Console.WriteLine(TestData.captain.UpperFullName());    // Captain Captain
Console.WriteLine(p1.UpperFullName());