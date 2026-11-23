using System.Security.Claims;

namespace Shared.Responses;

public sealed record AppUserDto(string UserId, string Email, IList<string> Roles, IList<Claim> Claims);
