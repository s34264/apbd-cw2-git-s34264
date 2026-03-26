using UniversityRentalService.Services;

namespace UniversityRentalService.Models;

public class RaportGenerator(UserService userService, DeviceService deviceService, RentalService rentalService)

{
    UserService userService = userService;
    DeviceService deviceService = deviceService;
    RentalService rentalService = rentalService;

    public void genrateRaport()
    {
        Console.WriteLine("==== Raport ====");
        Console.WriteLine("RENTALS: ");
        Console.WriteLine($"active {rentalService.getActiveRentalCount()}");
        Console.WriteLine($"in general {rentalService.getRentalCount()} \n");
        Console.WriteLine("USERS: ");
        Console.WriteLine($"in debt {userService.getUserInDebtCount()} ");
        Console.WriteLine($"in general {userService.getUserCount()} \n");
        Console.WriteLine("DEVICES: ");
        Console.WriteLine($"available {deviceService.getAvailableDeviceCount()}");
        Console.WriteLine($"in general {deviceService.getDeviceCount()}");
     
    }
}