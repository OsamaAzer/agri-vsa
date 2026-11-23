using AMS.API.Common.Helpers;

using Microsoft.AspNetCore.Authorization;

namespace AMS.API.Common.Interfaces;

public class IdentityService(UserManager<AppUser> userManager, IUserClaimsPrincipalFactory<AppUser> userClaimsPrincipalFactory, IAuthorizationService authorizationService) : IIdentityService
{
    public async Task<Result<AppUserDto>> AuthenticateAsync(string email, string password)
    {
        var user = await userManager.FindByEmailAsync(email);

        if (user is null)
            return Error.NotFound("User_not_found", $"User with email {UtilityHelper.MaskEmail(email)} not found.");

        if (!user.EmailConfirmed)
            return Error.Conflict("Email_not_confirmed", $"Email {UtilityHelper.MaskEmail(email)} not confirmed.");

        if (!await userManager.CheckPasswordAsync(user, password))
            return Error.Conflict("Invalid_login_attempt", "Email or password are incorrect.");

        return new AppUserDto(user.Id, user.Email!, await userManager.GetRolesAsync(user), await userManager.GetClaimsAsync(user));
    }

    public async Task<bool> AuthorizeAsync(string userId, string? policyName)
    {
        var user = await userManager.FindByIdAsync(userId);

        if (user is null) return false;

        var principal = await userClaimsPrincipalFactory.CreateAsync(user);

        var result = await authorizationService.AuthorizeAsync(principal, policyName!);

        return result.Succeeded;
    }

    public async Task<Result<AppUserDto>> GetUserByIdAsync(string userId)
    {
        var user = await userManager.FindByIdAsync(userId);

        if (user is null)
            return Error.NotFound("User_not_found", $"User with id {userId} not found.");

        var roles = await userManager.GetRolesAsync(user);
        var claims = await userManager.GetClaimsAsync(user);

        return new AppUserDto(user.Id, user.Email!, roles, claims);
    }

    public async Task<string?> GetUserNameAsync(string userId)
    {
        var user = await userManager.FindByIdAsync(userId);
        return user?.UserName;
    }

    public async Task<bool> IsInRoleAsync(string userId, string role)
    {
        var user = await userManager.FindByIdAsync(userId);
        return user is not null && await userManager.IsInRoleAsync(user, role);
    }

}
