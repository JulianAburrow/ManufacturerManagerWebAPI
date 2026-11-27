using ManufacturerManagerUI;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddMudServices();

// Login: reads Authority and ClientId from the "AzureAd" section of appsettings.json
builder.Services.AddMsalAuthentication(options =>
{
    builder.Configuration.Bind("AzureAd", options.ProviderOptions.Authentication);

    // Ask for the API scope at login so a token for your API is available
    options.ProviderOptions.DefaultAccessTokenScopes.Add(
        builder.Configuration["ManufacturerApi:Scope"]!);

    options.ProviderOptions.LoginMode = "redirect";

    options.UserOptions.RoleClaim = "roles";
}).AddAccountClaimsPrincipalFactory<RolesAccountFactory>();

builder.Services.AddAuthorizationCore(options =>
{
    options.AddPolicy("CanView", p => p.RequireRole("CanView", "CanEdit", "CanAdmin"));
    options.AddPolicy("CanEdit", p => p.RequireRole("CanEdit", "CanAdmin"));
    options.AddPolicy("CanAdmin", p => p.RequireRole("CanAdmin"));
});

// This handler attaches the access token to calls made to your API
builder.Services.AddScoped<ApiAuthorizationHandler>();

var apiBaseUrl = builder.Configuration["ManufacturerApi:BaseUrl"]
    ?? throw new InvalidOperationException(
        "ManufacturerApi:BaseUrl is missing from wwwroot/appsettings.json");

builder.Services.AddHttpClient("ManufacturerApi",
        client => client.BaseAddress = new Uri(apiBaseUrl))
    .AddHttpMessageHandler<ApiAuthorizationHandler>();

// Components that inject a plain HttpClient now get the authenticated one
builder.Services.AddScoped(sp =>
    sp.GetRequiredService<IHttpClientFactory>().CreateClient("ManufacturerApi"));

await builder.Build().RunAsync();