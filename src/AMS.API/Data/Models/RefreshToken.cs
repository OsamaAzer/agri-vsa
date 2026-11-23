namespace AMS.API.Features.Identity;

public sealed class RefreshToken : AuditableEntity
{
    public string? Token { get; set; }
    public string? UserId { get; set; }
    public DateTimeOffset ExpiresOnUtc { get; set; }
}
