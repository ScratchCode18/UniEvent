using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using UniEvent.Models;

namespace UniEvent.Services;

public class ApplicationUserClaimsPrincipalFactory
    : UserClaimsPrincipalFactory<ApplicationUser, IdentityRole>
{
    public ApplicationUserClaimsPrincipalFactory(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IOptions<IdentityOptions> optionsAccessor)
        : base(userManager, roleManager, optionsAccessor)
    {
    }

    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(ApplicationUser user)
    {
        var identity = await base.GenerateClaimsAsync(user);

        identity.AddClaim(new Claim("FullName", user.FullName ?? string.Empty));
        identity.AddClaim(new Claim("AccountStatus", user.IsActive ? "Active" : "Inactive"));

        var roles = await UserManager.GetRolesAsync(user);
        if (roles.Contains("Admin"))
        {
            identity.AddClaim(new Claim("Permission", "CanManageUsers"));
            identity.AddClaim(new Claim("Permission", "CanApproveEvents"));
        }

        if (roles.Contains("Organizer"))
        {
            identity.AddClaim(new Claim("Permission", "CanManageEvents"));
        }

        if (roles.Contains("Student"))
        {
            identity.AddClaim(new Claim("Permission", "CanRegisterForEvents"));
        }

        return identity;
    }
}
