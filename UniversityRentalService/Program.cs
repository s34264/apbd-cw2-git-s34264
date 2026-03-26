using UniversityRentalService.Services;
using UniversityRentalService.Models;
using UniversityRentalService.Models.Devices;
using UniversityRentalService.Models.Users;

//=======================================================

DeviceService deviceService = new DeviceService();
UserService userService = new UserService();
RentalService rentalService = new RentalService();

Laptop device1 = new Laptop("PC200");
Projector device2 = new Projector("PROJ30");
Keyboard device3 = new Keyboard("KEYB10");

Student user1 = new Student("Adam", "Kowalski");
Employee user2 = new Employee("Ola", "Mazurkiewicz");


deviceService.AddDevice(device1);
deviceService.AddDevice(device2);
deviceService.AddDevice(device3);
userService.AddUser(user1);
userService.AddUser(user2);


//Successful rental: ======================================

Console.WriteLine("\n[Successful rental]: ");
Rental rental1 = new Rental(user1, device1, DateTime.Now, DateTime.Now.AddDays(2));
Rental rental2 = new Rental(user2, device2, new DateTime(2026, 1, 10), new DateTime(2026, 2, 10));
rentalService.AddRental(rental1);
rentalService.AddRental(rental2);
foreach (var rental in rentalService.ActiveRentals()) Console.WriteLine(rental);

//Unsuccessful action: =====================================

Console.WriteLine("\n[Unuccessful action]: ");
try
{
 Rental rental3 = new Rental(user1, device2, new DateTime(2026, 3, 15), new DateTime(2026, 4, 20));
 rentalService.AddRental(rental3);
}
catch (Exception e)
{
 Console.WriteLine(e.Message);
}

//Timely return: ===========================================

Console.WriteLine("\n[Timely return]: ");
rentalService.settleRental(rental1);
Console.WriteLine($"User {rental1.User} balance after return: {rental1.User.balance}");

//Late return: =============================================
Console.WriteLine("\n[Late return]: ");
rentalService.settleRental(rental2);
Console.WriteLine($"User {rental2.User} balance after return: {rental2.User.balance}");

//Raport ==================================================

Console.WriteLine("\n[Raport generation]: ");
RaportGenerator raportGenerator = new RaportGenerator(userService, deviceService, rentalService);
raportGenerator.genrateRaport();




