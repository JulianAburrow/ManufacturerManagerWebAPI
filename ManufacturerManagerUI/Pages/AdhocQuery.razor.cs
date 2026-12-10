using Microsoft.Data.SqlClient;

namespace ManufacturerManagerUI.Pages;

public partial class AdhocQuery
{
    private string QueryText = string.Empty;

    private bool IsThinking = false;

    private string? MessageToDisplay = null;

    private AdhocQueryResponseDTO? Response;

    private CancellationTokenSource? _cts;

    private string? ErrorMessage = null;

    protected async override Task OnInitializedAsync()
    {
        MainLayout.SetHeaderValue("Adhoc Query");
    }

    protected override void OnInitialized()
    {
        MainLayout.SetBreadCrumbs(
        [
            GetHomeBreadcrumbItem(),
            new BreadcrumbItem("Adhoc Query", "/adhocquery", true)
        ]);
    }

    protected void OnClearClicked()
    {
        QueryText = string.Empty;
    }

    protected async Task OnQueryClicked()
    {
        IsThinking = true;
        MessageToDisplay = null;
        Response = null;
        ErrorMessage = null;

        _cts?.Cancel();
        _cts = new CancellationTokenSource();

        if (string.IsNullOrWhiteSpace(QueryText))
        {
            MessageToDisplay = "Please enter a query.";
            IsThinking = false;
            return;
        }

        try
        {
            var request = new AdhocQueryRequestDTO
            {
                QueryText = QueryText
            };

            var response = await Http.PostAsync(
                AdhocQueryEndpoint,
                JsonContent.Create(request),
                _cts.Token);

            Response = await response.Content
                .ReadFromJsonAsync<AdhocQueryResponseDTO>(
                    cancellationToken: _cts.Token)
                ?? new();
        }
        catch (SqlException ex)
        {
            MessageToDisplay = "There was an error executing the command.";
            ErrorMessage = ex.Message;
        }
        catch (Exception ex)
        {
            MessageToDisplay = "An error occurred while processing the query.";
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsThinking = false;
            //StateHasChanged();
        }
    }

    protected void OnCancelClicked()
    {
        _cts?.Cancel();
        IsThinking = false;
    }
}
