namespace UniversityRentalService.Models.Users;

public class Employee(string name, string surname) : User(name, surname)
{
    public override int maxRentalAmount()
    {
        return 5;
    }
}