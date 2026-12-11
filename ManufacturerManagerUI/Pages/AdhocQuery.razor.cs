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
        if (string.IsNullOrWhiteSpace(QueryText))
        {
            MessageToDisplay = "Please enter a query.";
            return;
        }

        IsThinking = true;
        MessageToDisplay = null;
        ErrorMessage = null;
        Response = null;

        _cts?.Cancel();
        _cts = new CancellationTokenSource();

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

            response.EnsureSuccessStatusCode();

            if (!response.IsSuccessStatusCode)
            {
                ErrorMessage = await response.Content.ReadAsStringAsync();

                MessageToDisplay = "The query could not be executed.";

                return;
            }

            Response = await response.Content
                .ReadFromJsonAsync<AdhocQueryResponseDTO>(
                    cancellationToken: _cts.Token)
                ?? new();

            if (!string.IsNullOrWhiteSpace(Response.Message))
            {
                MessageToDisplay = Response.Message;
                if (MessageToDisplay.StartsWith("REFUSAL:", StringComparison.OrdinalIgnoreCase))
                {
                    MessageToDisplay = MessageToDisplay.Replace("REFUSAL:", "");
                }
            }
        }
        catch (OperationCanceledException) when (_cts.IsCancellationRequested)
        {
            MessageToDisplay = "Query cancelled.";
        }
        catch (Exception ex)
        {
            MessageToDisplay = "An error occurred while processing the query.";
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsThinking = false;
        }
    }

    protected void OnCancelClicked()
    {
        _cts?.Cancel();
    }
}