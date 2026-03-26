namespace UniversityRentalService.Exceptions;

public class NoSuchObjectException(int id) : Exception($"Object with id {id} was not found.");