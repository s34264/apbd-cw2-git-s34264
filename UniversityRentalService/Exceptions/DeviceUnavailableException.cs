namespace UniversityRentalService.Exceptions;

public class DeviceUnavailableException(int id) : Exception($"Device with id {id} is unavailable");