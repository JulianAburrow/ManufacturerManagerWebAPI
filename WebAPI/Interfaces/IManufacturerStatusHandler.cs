namespace ManufacturerManagerBusinessLayer.Interfaces;

public interface IManufacturerStatusHandler
{
    Task<List<ManufacturerStatusDTO>> GetManufacturerStatusesAsync();
}