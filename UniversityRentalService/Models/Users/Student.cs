namespace UniversityRentalService.Models.Users;

public class Student(string name, string surname) : User(name, surname)
{
    public override int maxRentalAmount()
    {
        return 2;
    }
}