using UniversityRentalService.Models;

namespace UniversityRentalService.Services;

public class UserService
{
    private List<User> _users = new List<User>();
    
    public void AddUser(User user)
    {
        _users.Add(user);
    }

    public int getUserInDebtCount()
    {
        return _users.Where(user => user.balance < 0).Count();
    }

    public int getUserCount()
    {
        return _users.Count;
    }
}