namespace UniversityRentalService.Exceptions;

public class TooMuchRentalsException(int userId) : Exception($"User with id {userId} has too much active rentals");