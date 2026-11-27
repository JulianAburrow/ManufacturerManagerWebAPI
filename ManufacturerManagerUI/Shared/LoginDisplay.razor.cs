using Microsoft.AspNetCore.Components.WebAssembly.Authentication;

namespace ManufacturerManagerUI.Shared;

public partial class LoginDisplay
{
    private void BeginLogout()
    {
        Navigation.NavigateToLogout("authentication/logout", "/");
    }
}