namespace AMS.API.Common.Interfaces;

public interface IIdentityService
{
    Task<Result<AppUserDto>> AuthenticateAsync(string email, string password);

    Task<bool> AuthorizeAsync(string userId, string? policyName);

    Task<Result<AppUserDto>> GetUserByIdAsync(string userId);

    Task<string?> GetUserNameAsync(string userId);

    Task<bool> IsInRoleAsync(string userId, string role);
}
