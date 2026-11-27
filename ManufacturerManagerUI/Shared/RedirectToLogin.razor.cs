using Microsoft.AspNetCore.Components.WebAssembly.Authentication;

namespace ManufacturerManagerUI.Shared;

public partial class RedirectToLogin
{
    protected override void OnInitialized()
    {
        Navigation.NavigateToLogin("authentication/login");
    }
}