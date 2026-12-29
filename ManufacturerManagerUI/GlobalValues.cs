namespace ManufacturerManagerUI;

public static class GlobalValues
{
    public static string AdhocQueryEndpoint { get; set; } = "api/AdhocQuery";
    public static string CategoriesEndpoint { get; set; } = "api/Category";
    public static string ColoursEndpoint { get; set; } = "api/Colour";
    public static string ColourJustificationsEndpoint { get; set; } = "api/ColourJustification";
    public static string HelpDocumentsEndpoint { get; set; } = "api/HelpDocument";
    public static string ManufacturersEndpoint { get; set; } = "api/Manufacturer";
    public static string ModelsEndpoint { get; set; } = "api/Model";
    public static string RagAIEndpoint { get; set; } = "api/RagAI";

    public static int SelectValue = 0;

    public static string Select = "Select";

    public static int NoneValue = 0;

    public static string None = "None";
}
