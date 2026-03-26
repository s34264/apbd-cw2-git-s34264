using UniversityRentalService.Enums;

namespace UniversityRentalService.Models;

public class Rental(User user, Device device, DateTime from, DateTime to)
{
    private static int _nextId = 1;

    public int Id { get; } = _nextId++;
    public User User { get; set; } = user;
    public Device Device { get; set; } = device;
    public DateTime From { get; set; } = from;
    public DateTime To { get; set; } = to;
    public RentalStatus Status { get; set; } = RentalStatus.ACTIVE;

    public override string ToString()
    {
        return $"Rental {Id} | {User} | {Device} | {From} | {To}";
    }
}