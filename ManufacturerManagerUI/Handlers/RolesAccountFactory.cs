using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication.Internal;

namespace ManufacturerManagerUI.Handlers;

public class RolesAccountFactory : AccountClaimsPrincipalFactory<RemoteUserAccount>
{
    public RolesAccountFactory(IAccessTokenProviderAccessor accessor) : base(accessor)
    {
    }

    public override async ValueTask<ClaimsPrincipal> CreateUserAsync(
        RemoteUserAccount account, RemoteAuthenticationUserOptions options)
    {
        var user = await base.CreateUserAsync(account, options);

        if (user.Identity is ClaimsIdentity identity && identity.IsAuthenticated)
        {
            foreach (var claim in identity.FindAll("roles").ToList())
            {
                identity.RemoveClaim(claim);

                var values = claim.Value.TrimStart().StartsWith('[')
                    ? JsonSerializer.Deserialize<string[]>(claim.Value) ?? []
                    : new[] { claim.Value };

                foreach (var role in values)
                {
                    identity.AddClaim(new Claim("roles", role));
                }
            }
        }

        return user;
    }
}