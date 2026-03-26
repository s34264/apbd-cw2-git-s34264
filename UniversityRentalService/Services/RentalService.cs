using System.Security.AccessControl;
using UniversityRentalService.Enums;
using UniversityRentalService.Exceptions;
using UniversityRentalService.Models;
namespace UniversityRentalService.Services;

public class RentalService
{
    private List<Rental> _rentals = new List<Rental>();

    private double fee { get; set; } = 5;

    public void AddRental(Rental rental)
    {
        if (rental.Device.Status == DeviceStatus.UNAVAILABLE) throw new DeviceUnavailableException(rental.Device.Id);
        if (exceedsLimit(rental.User)) throw new TooMuchRentalsException(rental.User.Id);
        
        rental.Device.Status = DeviceStatus.UNAVAILABLE;
        
        _rentals.Add(rental);
    }

    public void settleRental(Rental rental)
    {
        rental.User.balance -= calculateFee(rental);
        rental.Status =  RentalStatus.INACTIVE;
        rental.Device.Status = DeviceStatus.AVAILABLE;
    }

    //To implement:
    public List<Rental> ActiveRentals()
    {
        return _rentals.Where(rental => rental.Status == RentalStatus.ACTIVE).ToList();
    }

    public int getRentalCount()
    {
        return _rentals.Count;
    }

    public int getActiveRentalCount()
    {
        return _rentals.Where(rental => rental.Status == RentalStatus.ACTIVE).Count();
    }

    public int getUserActiveRentalCount(User user)
    {
        return _rentals.Select(rental => rental.User.Id == user.Id && rental.Status == RentalStatus.ACTIVE).Count();
    }

    public bool exceedsLimit(User user)
    {
        return getUserActiveRentalCount(user) >= user.maxRentalAmount() ? true : false;
    }

    public Rental findById(int id)
    {
        foreach(var rental in _rentals) if(rental.Id == id) return rental;
        throw new NoSuchObjectException(id);
    }

    public double calculateFee(Rental rental)
    {
        if (DateTime.Now > rental.To) 
        {
            return 10;
        }
        else
        {
            return 0;
        }
    }
}