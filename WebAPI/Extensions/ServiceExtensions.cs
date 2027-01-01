using ManufacturerManagerBusinessLayer.Services;
using MMBusinessLayer.Services;
using WebAPI.Interfaces;
using WebAPI.Services;

namespace ManufacturerManagerBusinessLayer.Extensions;

public static class ServiceExtensions
{
    public static void ConfigureSqlConnections(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContextFactory<ManufacturerManagerDbContext>(
            options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("ManufacturerManager")));
    }

    public static void AddDependencies(this IServiceCollection services)
    {
        services.AddTransient<ICategoryHandler, CategoryHandler>();
        services.AddTransient<IColourHandler, ColourHandler>();
        services.AddTransient<IColourJustificationHandler, ColourJustificationHandler>();
        services.AddTransient<IHelpDocumentHandler, HelpDocumentHandler>();
        services.AddTransient<IManufacturerHandler, ManufacturerHandler>();
        services.AddTransient<IManufacturerStatusHandler, ManufacturerStatusHandler>();
        services.AddTransient<IModelManagementService, ModelManagementService>();
        services.AddTransient<IWidgetHandler, WidgetHandler>();
        services.AddTransient<IWidgetStatusHandler, WidgetStatusHandler>();

        services.AddTransient<INaturalLanguageService, NaturalLanguageService>();
        services.AddTransient<IAdhocQueryHandler, AdhocQueryHandler>();

        services.AddTransient<IRagAIService, RagAIService>();
        services.AddHttpClient<OllamaService>();
        services.AddSingleton<ILlmClient, OllamaService>();
    }
}