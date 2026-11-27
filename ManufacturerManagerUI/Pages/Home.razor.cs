using Microsoft.AspNetCore.Components.Authorization;

namespace ManufacturerManagerUI.Pages;

public partial class Home
{
    [CascadingParameter]
    private Task<AuthenticationState>? AuthenticationStateTask { get; set; }

    protected override async Task OnInitializedAsync()
    {
        await base.OnInitializedAsync();

        if (AuthenticationStateTask is null)
            return;

        var authState = await AuthenticationStateTask;

        if (authState.User.Identity?.IsAuthenticated == true)
        {
            MainLayout.SetHeaderValue("Home");
            MainLayout.SetBreadCrumbs(
            [
                GetHomeBreadcrumbItem(true),
        ]);
        }
    }
}
