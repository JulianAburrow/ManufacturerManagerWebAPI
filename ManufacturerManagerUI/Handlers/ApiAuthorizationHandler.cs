using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;

namespace ManufacturerManagerUI.Handlers;

public class ApiAuthorizationHandler : AuthorizationMessageHandler
{
    public ApiAuthorizationHandler(IAccessTokenProvider provider,
        NavigationManager navigation, IConfiguration config)
        : base(provider, navigation)
    {
        ConfigureHandler(
            authorizedUrls: new[] { config["ManufacturerApi:BaseUrl"]! },
            scopes: new[] { config["ManufacturerApi:Scope"]! });
    }
}