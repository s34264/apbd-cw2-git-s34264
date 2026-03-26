namespace UniversityRentalService.Models;

public abstract class User(string name, string surname)
{
    private static int _nextId = 1;
    
    public int Id { get; } = _nextId++;
    public string Name { get; set; } = name;
    public string Surname { get; set; } = surname;
    public double balance { get; set; } = 0.0;

    public override string ToString()
    {
        return name + " " + surname;
    }

    public abstract int maxRentalAmount();
}