using UniversityRentalService.Enums;
using UniversityRentalService.Models;

namespace UniversityRentalService.Services;

public class DeviceService
{
    private List<Device> _devices = new List<Device>();

    public void AddDevice(Device device)
    {
        _devices.Add(device);
    }


    public void displayAll()
    {
        int num = 1;
        foreach (var device in _devices) 
            Console.WriteLine($"{num++}. {device}");
    }
    

    public void displayAvailable()
    {
        int num = 1;
        foreach (var device in _devices) 
            if (device.Status == DeviceStatus.AVAILABLE) Console.WriteLine($"{num++}. {device}");
    }

    public int getDeviceCount()
    {
        return _devices.Count;
    }

    public int getAvailableDeviceCount()
    {
        return _devices.Where(device => device.Status == DeviceStatus.AVAILABLE).Count();
    }
}