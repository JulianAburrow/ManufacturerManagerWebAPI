namespace ManufacturerManagerUI.Shared.Components;

public partial class AdHocQueryResultsComponent
{
    [Parameter] public AdhocQueryResponseDTO AdhocQueryResponse { get; set; } = null!;
}