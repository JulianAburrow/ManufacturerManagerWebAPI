namespace ManufacturerManagerBusinessLayer.Interfaces;

public interface IWidgetStatusHandler
{
    Task<List<WidgetStatusDTO>> GetWidgetStatusesAsync();
}
